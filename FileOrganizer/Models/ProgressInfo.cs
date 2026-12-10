namespace FileOrganizer.Models
{
	internal class ProgressInfo(int value, int valueMax, string message)
	{
		public int Value { get; private set; } = value;
		public int ValueMax { get; private set; } = valueMax;
		public string Message { get; private set; } = message;
	}
}
