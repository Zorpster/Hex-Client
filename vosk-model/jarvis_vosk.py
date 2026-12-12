import sys, os, json, signal
from vosk import Model, KaldiRecognizer
import pyaudio

signal.signal(signal.SIGINT, lambda *_: sys.exit(0))

# args: mod_names (comma-separated), prefix (optional, default "jarvis")
mod_names = []
prefix = "jarvis"
if len(sys.argv) > 1:
    mod_names = [m.strip().lower() for m in sys.argv[1].split(",") if m.strip()]
if len(sys.argv) > 2 and sys.argv[2].strip():
    prefix = sys.argv[2].strip().lower()

model_path = os.path.join(os.path.dirname(os.path.abspath(__file__)), "vosk-model-en-us-0.22-lgraph")
if not os.path.exists(model_path):
    model_path = os.path.join(os.path.dirname(os.path.abspath(__file__)), "vosk-model-small-en-us-0.15")
if not os.path.exists(model_path):
    print("ERROR: Model not found at " + model_path, file=sys.stderr, flush=True)
    sys.exit(1)

model = Model(model_path)

# build grammar with all valid phrases for instant recognition
prefixes = [prefix]
if len(prefix) >= 4:
    prefixes.append(prefix[:-1])
if len(prefix) >= 5:
    prefixes.append(prefix[:-2])
actions = ["", "turn on", "turn off", "enable", "disable", "activate", "deactivate", "oxygen"]
grammar_words = set()
for p in prefixes:
    grammar_words.add(p)
    for a in actions:
        for m in mod_names:
            phrase = f"{p} {a} {m}".replace("  ", " ").strip()
            for w in phrase.split():
                grammar_words.add(w)

# build individual mod name words for matching
mod_words = set()
for m in mod_names:
    for w in m.split():
        if len(w) >= 2:
            mod_words.add(w)

if grammar_words:
    grammar = json.dumps(list(grammar_words))
    rec = KaldiRecognizer(model, 16000, grammar)
else:
    rec = KaldiRecognizer(model, 16000)

p = pyaudio.PyAudio()
stream = p.open(format=pyaudio.paInt16, channels=1, rate=16000, input=True, frames_per_buffer=4000)

print("JARVIS_READY", flush=True)

sent_partial = False
while True:
    data = stream.read(4000, exception_on_overflow=False)
    if rec.AcceptWaveform(data):
        result = json.loads(rec.Result())
        text = result.get("text", "").strip()
        if text and not sent_partial:
            print(text, flush=True)
        sent_partial = False
        print("__RESET__", flush=True)
    else:
        partial = json.loads(rec.PartialResult())
        text = partial.get("partial", "").strip()
        if text and not sent_partial and any(j in text.lower() for j in prefixes):
            words = text.lower().split()
            jarv_idx = next((i for i, w in enumerate(words) if any(p in w for p in prefixes)), -1)
            after_jarvis = words[jarv_idx+1:] if jarv_idx >= 0 else []

            # strip action prefixes to find the mod name part
            stripped = list(after_jarvis)
            if stripped and stripped[0] in ("turn",):
                stripped.pop(0)
            if stripped and stripped[0] in ("on", "off"):
                stripped.pop(0)
            if stripped and stripped[0] in ("enable", "disable", "activate", "deactivate", "oxygen"):
                stripped.pop(0)

            # fire instantly if any word matches a mod name word
            has_mod = False
            if stripped:
                for sw in stripped:
                    if sw in mod_words:
                        has_mod = True
                        break
                    # fuzzy: check if any mod word starts with what we heard (3+ chars)
                    if len(sw) >= 3:
                        for mw in mod_words:
                            if mw.startswith(sw[:3]) or sw.startswith(mw[:3]):
                                has_mod = True
                                break
                    if has_mod:
                        break

            if has_mod:
                print(text, flush=True)
                sent_partial = True
