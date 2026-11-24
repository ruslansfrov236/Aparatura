

namespace aparatura.entity.Entity
{
    public sealed class Header : BaseEntity
    {
        public string Title { get; set; }= null!;   
        public string Description { get; set; }= null!;
        public string Content { get; set; } = null!;

        public string BackgroundImageUrl { get; set; } = null!;   

        public string ImageUrl { get; set; } = null!;
        [NotMapped]
        public IFormFile? UploadBackgroundImage { get; set; }


        [NotMapped]

        public IFormFile? UploadFile { get; set; }   


        public List<HeaderButton> Buttons { get; set; } = new List<HeaderButton>();
        public List<Feature> Features { get; set; } = new List<Feature>();  
    }
}
