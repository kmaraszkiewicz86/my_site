using System;
using System.Net.Http;
using BenchmarkDotNet.Attributes;

namespace WebApiBenchmark.Runners
{
    public abstract class Runner
    {
        [Params(100, 1000)]
        public int NumberOfLoops;

        protected abstract string apiController { get; }

        private readonly Uri _baseUri = new Uri("http://localhost:5555/");

        private readonly HttpClient _httpClient;

        public Runner()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = _baseUri
            };
        }

        [Benchmark]
        public void CallGetApiMethod()
        {
            for (var index = 0; index < NumberOfLoops; index++)
            {
                HttpResponseMessage _ = _httpClient.GetAsync(apiController).Result;
            }
        }
    }
}