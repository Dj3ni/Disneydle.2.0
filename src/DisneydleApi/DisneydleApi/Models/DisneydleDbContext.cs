using Microsoft.EntityFrameworkCore;

namespace DisneydleApi.Models
{
	public class DisneydleDbContext: DbContext
	{
		public DisneydleDbContext(DbContextOptions<DisneydleDbContext> options) : base(options) {	}

		public DbSet<Character> Character { get; set; }
		public DbSet<Song> Song { get; set; }
		public DbSet<Quote> Quote { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Character>()
				.HasMany(c => c.Songs)
				.WithMany(c => c.Singers)
				.UsingEntity(j => j.ToTable("CharacterSong")); //Nom de la table de jonction

			modelBuilder.Entity<Character>()
				.HasMany(c => c.Quotes)
				.WithOne(c =>c.Character)
				.HasForeignKey(q => q.CharacterId)
				.OnDelete(DeleteBehavior.Cascade);

			base.OnModelCreating(modelBuilder);
		}


	}
}
