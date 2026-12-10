using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSG.Airlock.Customization
{
    public enum CosmeticType
    {
        Color = 0,
        Hat = 1,
        Hand = 2,
        Skin = 3
    }
}

namespace Il2CppSG.Airlock.Localization
{
    public class CategoryPack : Il2CppObjectBase
    {
        public CategoryPack(System.IntPtr ptr) : base(ptr) { }
        public Il2CppReferenceArray<PhraseCategory> Pack { get; }
    }

    public class PhraseCategory : Il2CppObjectBase
    {
        public PhraseCategory(System.IntPtr ptr) : base(ptr) { }
        public Il2CppReferenceArray<UserString> Phrases { get; }
    }
}
