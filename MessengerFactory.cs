namespace ClipManager
{
    public static class MessengerFactory
    {
        public static IMessenger CreateMessenger()
        {
            return new MessengerUI();
        }
    }
}
