using Microsoft.AspNetCore.Identity;

namespace DisneydleApi.Models
{
	public class Character
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string ClothingColor { get; set; }
		public string Role { get; set; }
		public short ParutionYear { get; set; }
		public string Gender { get; set; }
		public string HairColor { get; set; }
		public string Type { get; set; }
		public string Continent { get; set; }

		public ICollection<Song> Songs { get; set; }
		public ICollection<Quote> Quotes { get; set;}

	}
}
