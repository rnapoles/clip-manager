namespace ClipManager
{
    public static class MessengerFactory
    {
        private static IMessenger instance;
        private static readonly object lockObject = new object();

        public static IMessenger CreateMessenger()
        {
            return new MessengerUI();
        }

        public static IMessenger GetInstance()
        {
            if (instance == null)
            {
                lock (lockObject)
                {
                    if (instance == null)
                    {
                        instance = new MessengerUI();
                    }
                }
            }
            return instance;
        }
    }
}
