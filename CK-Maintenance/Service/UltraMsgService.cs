using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;

public class UltraMsgService
{
    private readonly HttpClient _httpClient;

    public UltraMsgService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
public async Task<string> SendWhatsApp2(string phone, string message)
{
    var instanceId = "instance183771";
    var token = "vbns6vtqn6mh7wqjggg4k";

    // Check if destination is a group
    bool isGroup = phone.EndsWith("@g.us", StringComparison.OrdinalIgnoreCase);

    if (!isGroup)
    {
        // Clean normal phone number only
        phone = Regex.Replace(phone ?? "", @"\D", "");

        // Convert Egyptian number to international format
        if (phone.StartsWith("01") && phone.Length == 11)
        {
            phone = "20" + phone.Substring(1);
        }
    }

    var url = $"https://api.ultramsg.com/{instanceId}/messages/chat";

    var content = new FormUrlEncodedContent(new[]
    {
        new KeyValuePair<string,string>("token", token),
        new KeyValuePair<string,string>("to", phone),
        new KeyValuePair<string,string>("body", message)
    });

    var response = await _httpClient.PostAsync(url, content);

    return await response.Content.ReadAsStringAsync();
}
//public async Task<string> SendWhatsApp(string phone, string message)
//{
//    var instanceId = "instance183771";
//    var token = "vbns6vtqn6mh7wqjggg4k";

//    // Remove spaces and hidden characters
//    phone = Regex.Replace(phone ?? "", @"\D", "");

//    // Convert Egyptian local number to international format
//    if (phone.StartsWith("01") && phone.Length == 11)
//    {
//        phone = "20" + phone.Substring(1);
//    }

//    var url = $"https://api.ultramsg.com/{instanceId}/messages/chat";

//    var content = new FormUrlEncodedContent(new[]
//    {
//        new KeyValuePair<string,string>("token", token),
//        new KeyValuePair<string,string>("to", phone),
//        new KeyValuePair<string,string>("body", message)
//    });

//    var response = await _httpClient.PostAsync(url, content);

//    return await response.Content.ReadAsStringAsync();
//}
}