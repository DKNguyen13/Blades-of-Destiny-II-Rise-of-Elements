public struct CameraShakeMessage
{
    public float Duration { get; }
    public float Strength { get; }
    public int Vibrato { get; }
    public float Randomness { get; }

    public CameraShakeMessage(float duration, float strength, int vibrato, float randomness)
    {
        Duration = duration;
        Strength = strength;
        Vibrato = vibrato;
        Randomness = randomness;
    }
}