using Restaurante.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace SistemaRestaurante.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        public ApiService()
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:5001/")
            };
        }

        public async Task<List<ProductoDto>> ObtenerProductos()
        {
            var response = await _http.GetAsync("api/productos");

            if (!response.IsSuccessStatusCode)
                return new List<ProductoDto>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<ProductoDto>>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<ProductoDto>();
        }
    }
}