public struct SoundMessage
{
    public int PlayerID{ get; }
    public PlayerSound.SoundKey SoundKey { get; }

    public SoundMessage(int playerID, PlayerSound.SoundKey soundKey)
    {
        PlayerID = playerID;
        this.SoundKey = soundKey;
    }
}   