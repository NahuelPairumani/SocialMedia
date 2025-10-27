namespace SocialMedia.Core.CustomEntities
{
    public class PostUnderageCommentsResponse
    {
        public int IdPost { get; set; }
        public string PostDescription { get; set; }
        public int CantidadComentariosMenores { get; set; }
    }
}
