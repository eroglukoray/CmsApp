namespace CmsApp.Shared.DTOs.Contents
{
    public class UpdateContentRequest
    {
        public string Title { get; set; }
        public string Body { get; set; }

        public Guid UserId { get; set; }

    }

}
