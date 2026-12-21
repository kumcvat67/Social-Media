namespace List;
using System.ComponentModel.DataAnnotations;

public class Post
{
    private static int _counter;
    [Key]
    public string PostID{ get; set; } = Guid.NewGuid().ToString();
    public string username{get;set;}=null!;
    public string text{get; set;}=null!;
    private HashSet<string> LikesList = new HashSet<string>();
    public int likes {get;set;}= 0;
    public Post(string name, string PostText)
    {
        username = name;
        text = PostText;
    }
    public Post(){}
    public bool setLike(string username)
    {
        bool isAdded = LikesList.Add(username);
        if (isAdded)
        {
            likes++;
            return true;
        }
        else
        {
            likes--;
            LikesList.Remove(username);
            return false;
        }
    }
}

public class CommentPost : Post
{
    public string ParentPostId{get; set;}=null!;
    public CommentPost(){}
    public CommentPost(string user, string parentPost, string commentText): base(user, commentText)
    {
        ParentPostId = parentPost;
    }
}