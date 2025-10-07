namespace DisneydleApi.Models
{
	public class Song
	{
		public int Id { get; set; }
		public string Title { get; set; }
		public byte[]? Content { get; set; }
		public string? Clip { get; set; }

		public ICollection<Character> Singers { get; set; }
	}
}
