namespace aparatura.entity.Dto
{
    public sealed class CreateHeaderDto
    {
        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;
        public string Description { get; set; } = null!;
       
        [NotMapped]
        public IFormFile UploadBackgroundImage { get; set; }
        [NotMapped]
        public IFormFile UploadFile { get; set; }
    }
}
