namespace User.ScoreData
{
    [System.Serializable]
    public class ScoreData
    {
        public int highScore;
        public string playerName;
    }

    [System.Serializable]
    public class ScoreDataList
    {
        public ScoreData[] scoreDataArray;
    }
}