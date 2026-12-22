public class PostLike
{
    public string PostID{get; set;}=null!;
    public string username{get;set;}=null!;
    public PostLike(string postId, string username)
    {
        PostID=postId;
        this.username=username;
    }
    public PostLike(){}
}