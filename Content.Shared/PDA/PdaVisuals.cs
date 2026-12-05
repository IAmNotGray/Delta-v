using Robust.Shared.Serialization;

namespace Content.Shared.PDA
{
    [Serializable, NetSerializable]
    public enum PdaVisuals
    {
        IdCardInserted,
		PenInserted, // DeltaV - Pen Slot Visual
        PdaType 
    }

    [Serializable, NetSerializable]
    public enum PdaUiKey
    {
        Key
    }

}
