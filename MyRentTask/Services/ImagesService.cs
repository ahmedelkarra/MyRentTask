using Microsoft.AspNetCore.Components;
using MyRentTask.Models;

namespace MyRentTask.Services
{
    public class ImagesService
    {
        public List<ImageModel> resData;
        private readonly HttpClient _http;

        public ImagesService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<ImageModel>> GetImagesData(string id_hash)
        {
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("guid", "0e8d9575-7a20-4755-9c45-68e695131d8a");
                _http.DefaultRequestHeaders.Add("token", "559a513b-2b93-4575-b1b2-077e2f06379a");

                resData = await _http.GetFromJsonAsync<List<ImageModel>>($"https://apit.my-rent.net/objects/get_pictures_links?id_hash={id_hash}");

                if (resData == null)
                {
                    return new List<ImageModel>();
                }
                return resData;
            }
            catch (Exception es)
            {
                Console.WriteLine("There is an error : " + es);
                return new List<ImageModel>();
            }
        }
    }
}
