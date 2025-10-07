namespace DisneydleApi.Models
{
	public class Quote
	{
		public int Id { get; set; }
		public string Language { get; set; }
		public string Content { get; set; }
		public string? Clip { get; set; }

		public int CharacterId { get; set; }
		public Character Character { get; set; }
	}
}
