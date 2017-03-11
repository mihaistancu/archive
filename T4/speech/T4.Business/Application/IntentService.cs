using Microsoft.Cognitive.LUIS;

namespace T4.Business.Application
{
    public static class IntentService
    {
        public static LuisResult GetIntent(string text)
        {
            var client = new LuisClient("REDACTED_LUIS_APP_ID", "REDACTED_LUIS_KEY");
            return client.Predict(text).Result;
        }
    }
}
