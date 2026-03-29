namespace Mentorapp.Models
{
    public class Slider
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }=null!;
        public string Title { get; set; } = null!;
        public string Description { get; set; }
        = null!;
        public string ButtonLink { get; set; } = null!;
    }
}
