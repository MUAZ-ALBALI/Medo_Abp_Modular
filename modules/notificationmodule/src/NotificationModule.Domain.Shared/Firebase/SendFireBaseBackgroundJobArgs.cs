namespace NotificationModule.Firebase;

public class SendFireBaseBackgroundJobArgs
{
    public FirebaseMessage Message { get; set; }
    public string Topic { get; set; }
}