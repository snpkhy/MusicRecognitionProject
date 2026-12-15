using System;
using System.IO;
using RestSharp;
using RestSharp.Authenticators;
using System.Threading;

namespace MusicRecognitionProject.Services
{
    class ApiService : IApiService
    {
        public RestResponse RecognizeAudio(string path, CancellationTokenSource token)
        {
            byte[] audioBytes = File.ReadAllBytes(path);
            var options = new RestClientOptions("https://api.audd.io/");
            var client = new RestClient(options);

            var request = new RestRequest("recognize", Method.Post);
            request.AddFile("file", path);
            request.AddParameter("api_token", GetApiToken());
            request.AddParameter("return", "apple_music,spotify,musicbrainz,deezer,napster");

            return client.ExecuteAsync(request, token.Token).Result;
        }

        // The AudD token is read from the environment so it never lands in the repository.
        private static string GetApiToken()
        {
            var apiToken = Environment.GetEnvironmentVariable("AUDD_API_TOKEN");
            if (string.IsNullOrWhiteSpace(apiToken))
            {
                throw new InvalidOperationException("Set the AUDD_API_TOKEN environment variable to your AudD API token (https://dashboard.audd.io).");
            }
            return apiToken;
        }
    }
}
