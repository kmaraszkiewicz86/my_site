namespace MySite.Models
{
	public class ViewMessage
	{
		public string Message { get; set; }
		public bool IsError { get; set; }

		public ViewMessage(bool isError, string message)
		{
			Message = message;
			IsError = isError;
		}
	}
}