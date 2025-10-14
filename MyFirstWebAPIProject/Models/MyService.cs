namespace MyFirstWebAPIProject.Models
{

    public interface IMyservice
    {
        Task<String> GetExternalDataAsync();
    }
    public class MyService: IMyservice
    {
        private readonly HttpClient _httpclient;

        public MyService(HttpClient httpClient)
        {
            _httpclient = httpClient;
        }
        public async Task<String> GetExternalDataAsync()
        {
            var response = await _httpclient.GetAsync("https://google.com");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else if(response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
            {
                throw new HttpRequestException("Service is temporarily unavailable.", null, System.Net.HttpStatusCode.ServiceUnavailable);
            }
            else
            {
                // Throw an exception if the request failed, including the status code in the message.
                throw new HttpRequestException($"Request failed with status code: {response.StatusCode}");
            }
        }
    }
}
