using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
// Sử dụng thư viện JSON mặc định của .NET
using System.Text.Json;
using System.Text.Json.Serialization;

public class VietQRApiClient
{
    // Sử dụng một HttpClient instance duy nhất để có hiệu suất tốt
    private static readonly HttpClient client = new HttpClient();
    private const string ApiUrl = "https://api.vietqr.io/v2/generate";

    /// <summary>
    /// Lớp để biểu diễn dữ liệu gửi đi trong body của request
    /// </summary>
    public class QrGenerationRequest
    {
        [JsonPropertyName("accountNo")]
        public string AccountNo { get; set; }

        [JsonPropertyName("accountName")]
        public string AccountName { get; set; } // Tên tài khoản, không bắt buộc nhưng nên có

        [JsonPropertyName("acqId")]
        public string AcqId { get; set; } // Chính là Bank BIN

        [JsonPropertyName("amount")]
        public long Amount { get; set; }

        [JsonPropertyName("addInfo")]
        public string AddInfo { get; set; } // Nội dung chuyển khoản

        [JsonPropertyName("format")]
        public string Format { get; set; } = "text";

        [JsonPropertyName("template")]
        public string Template { get; set; } = "compact2";
    }

    /// <summary>
    /// Lớp để biểu diễn dữ liệu nhận về từ API
    /// </summary>
    public class QrGenerationResponse
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("desc")]
        public string Desc { get; set; }

        [JsonPropertyName("data")]
        public QrData Data { get; set; }
    }

    public class QrData
    {
        [JsonPropertyName("qrDataURL")]
        public string QrDataURL { get; set; }
    }


    // Dán hàm này vào trong class VietQRApiClient
    public static async Task<byte[]> GenerateQrCodeAsync(long amount, string invoiceId)
    {
        // --- THAY ĐỔI THÔNG TIN CỐ ĐỊNH CỦA NHÀ THUỐC TẠI ĐÂY ---
        const string BANK_BIN = "970422";      // Mã BIN của MB Bank
        const string ACCOUNT_NO = "9999996868777"; // STK của nhà thuốc
        const string ACCOUNT_NAME = "NGUYEN QUANG HOANG"; // Tên chủ tài khoản
                                                          // -----------------------------------------------------------

        var requestData = new QrGenerationRequest
        {
            AcqId = BANK_BIN,
            AccountNo = ACCOUNT_NO,
            AccountName = ACCOUNT_NAME,
            Amount = amount,
            AddInfo = $"Thanh toan HD {invoiceId}", // Nội dung chuyển khoản tự động
            Format = "text",
            Template = "compact2"
        };

        try
        {
            string jsonPayload = JsonSerializer.Serialize(requestData);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync(ApiUrl, content);
            response.EnsureSuccessStatusCode();

            string responseBody = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<QrGenerationResponse>(responseBody);

            if (apiResponse?.Code == "00" && apiResponse.Data != null)
            {
                string pureBase64 = apiResponse.Data.QrDataURL.Split(',')[1];
                return Convert.FromBase64String(pureBase64);
            }
            else
            {
                // Ném lỗi để form gọi có thể bắt và hiển thị
                throw new Exception($"Lỗi từ VietQR API: {apiResponse?.Desc}");
            }
        }
        catch (Exception ex)
        {
            // Ném lại lỗi để lớp giao diện xử lý
            throw new Exception("Không thể tạo mã QR. Vui lòng kiểm tra kết nối mạng.", ex);
        }
    }
}