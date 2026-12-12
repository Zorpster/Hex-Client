import sys, os, json, signal
from vosk import Model, KaldiRecognizer
import pyaudio

signal.signal(signal.SIGINT, lambda *_: sys.exit(0))

model_path = os.path.join(os.path.dirname(os.path.abspath(__file__)), "vosk-model-en-us-0.22-lgraph")
if not os.path.exists(model_path):
    model_path = os.path.join(os.path.dirname(os.path.abspath(__file__)), "vosk-model-small-en-us-0.15")
if not os.path.exists(model_path):
    print("ERROR: Model not found at " + model_path, file=sys.stderr, flush=True)
    sys.exit(1)

model = Model(model_path)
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
        if text and not sent_partial and "jarv" in text.lower():
            words = text.lower().split()
            jarv_idx = next((i for i, w in enumerate(words) if "jarv" in w), -1)
            after_jarvis = words[jarv_idx+1:] if jarv_idx >= 0 else []
            # wait for more words if we only have a prefix that needs a mod name
            wait_prefixes = [
                ["no"], ["know"], ["now"],
                ["turn", "on"], ["turn", "off"], ["turn"],
                ["enable"], ["disable"],
                ["activate"], ["deactivate"],
            ]
            should_wait = False
            for pfx in wait_prefixes:
                if after_jarvis == pfx or (len(after_jarvis) <= len(pfx) and after_jarvis == pfx[:len(after_jarvis)]):
                    should_wait = True
                    break
            if should_wait:
                pass
            elif len(after_jarvis) >= 1:
                print(text, flush=True)
                sent_partial = True
