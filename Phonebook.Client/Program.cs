using System.Text;
using System.Text.Json;

string baseUrl = "http://localhost:5000";
var client = new HttpClient();

string? jwtToken = null;

while (true)
{
    Console.WriteLine("\n Телефонный справочник");
    Console.WriteLine("1. Регистрация");
    Console.WriteLine("2. Вход");
    Console.WriteLine("3. Добавить контакт");
    Console.WriteLine("4. Просмотреть контакты");
    Console.WriteLine("5. История запросов");
    Console.WriteLine("6. Изменить контакт");
    Console.WriteLine("7. Удалить контакт");
    Console.WriteLine("8. Поиск контактов");
    Console.WriteLine("9. Сменить пароль");
    Console.WriteLine("10. Очистить историю");
    Console.WriteLine("0. Выход");Console.Write("Выберите действие: ");
    var choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            await RegisterAsync(client, baseUrl);
            break;
        case "2":
            jwtToken = await LoginAsync(client, baseUrl);
            break;
        case "3":
            if (string.IsNullOrEmpty(jwtToken))
                Console.WriteLine("Сначала войдите в систему!");
            else
                await AddContactAsync(client, baseUrl, jwtToken);
            break;
        case "4":
            if (string.IsNullOrEmpty(jwtToken))
                Console.WriteLine("Сначала войдите в систему!");
            else
                await GetContactsAsync(client, baseUrl, jwtToken);
            break;
        case "5":
            if (string.IsNullOrEmpty(jwtToken))
                Console.WriteLine("Сначала войдите в систему!");
            else
                await GetHistoryAsync(client, baseUrl, jwtToken);
            break;
        case "6":
            if (string.IsNullOrEmpty(jwtToken))
                Console.WriteLine("Сначала войдите в систему!");
            else
                await UpdateContactAsync(client, baseUrl, jwtToken);
            break;
        case "7":
            if (string.IsNullOrEmpty(jwtToken))
                Console.WriteLine("Сначала войдите в систему!");
            else
                await DeleteContactAsync(client, baseUrl, jwtToken);
            break;
        case "8":
            if (string.IsNullOrEmpty(jwtToken))
                Console.WriteLine("Сначала войдите в систему!");
            else
                await SearchContactsAsync(client, baseUrl, jwtToken);
            break;
        case "9":
            if (string.IsNullOrEmpty(jwtToken))
                Console.WriteLine("Сначала войдите в систему!");
            else
                jwtToken = await ChangePasswordAsync(client, baseUrl, jwtToken);
            break;
        case "10":
            if (string.IsNullOrEmpty(jwtToken))
                Console.WriteLine("Сначала войдите в систему!");
            else
                await ClearHistoryAsync(client, baseUrl, jwtToken);
            break;
        case "0":
            Console.WriteLine("До свидания!");
            return;
        default:
            Console.WriteLine("Неверный выбор.");
            break;
    }
}

//методы 

async Task<string?> LoginAsync(HttpClient client, string baseUrl)
{
    Console.Write("Логин: ");
    var username = Console.ReadLine();
    Console.Write("Пароль: ");
    var password = Console.ReadLine();

    var request = new { Username = username, Password = password };
    var json = JsonSerializer.Serialize(request);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    var response = await client.PostAsync($"{baseUrl}/auth/login", content);
    if (response.IsSuccessStatusCode)
    {
        var responseJson = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseJson);
        var token = doc.RootElement.GetProperty("token").GetString();
        Console.WriteLine("Успешный вход!");
        return token;
    }
    else
    {
        var errorBody = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Ошибка входа: {response.StatusCode}");
        Console.WriteLine($"Детали: {errorBody}");
        return null;
    }
}

async Task RegisterAsync(HttpClient client, string baseUrl)
{
    Console.Write("Логин: ");
    var username = Console.ReadLine();
    Console.Write("Пароль: ");
    var password = Console.ReadLine();

    var request = new { Username = username, Password = password };
    var json = JsonSerializer.Serialize(request);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    var response = await client.PostAsync($"{baseUrl}/auth/register", content);
    if (response.IsSuccessStatusCode)
    {
        Console.WriteLine("Регистрация успешна!");
    }
    else
    {
        var errorBody = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Ошибка регистрации: {response.StatusCode}");
        Console.WriteLine($"Детали: {errorBody}");
    }
}

async Task AddContactAsync(HttpClient client, string baseUrl, string token)
{
    Console.Write("Имя: ");
    var name = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(name))
    {
        Console.WriteLine("Имя не может быть пустым.");
        return;
    }

    Console.Write("Телефон (11 цифр): ");
    var phone = Console.ReadLine()?.Trim(); 
    if (string.IsNullOrEmpty(phone) || phone.Length != 11 || !phone.All(char.IsDigit))
    {
        Console.WriteLine("Номер телефона должен содержать ровно 11 цифр.");
        return;
    }

    Console.Write("Email: ");
    var email = Console.ReadLine()?.Trim();
    Console.Write("Адрес: ");
    var address = Console.ReadLine()?.Trim();
    var request = new
    {
        Name = name,
        Phone = phone,
        Email = email ?? "",
        Address = address ?? ""
    };

    var json = JsonSerializer.Serialize(request);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/contacts")
    {
        Content = content
    };
    httpRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

    var response = await client.SendAsync(httpRequest);
    Console.WriteLine(response.IsSuccessStatusCode ? "Контакт добавлен!" : $"Ошибка: {response.StatusCode}");
}

async Task GetContactsAsync(HttpClient client, string baseUrl, string token)
{
    var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/contacts");
    httpRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    var response = await client.SendAsync(httpRequest);

    if (response.IsSuccessStatusCode)
    {
        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0)
        {
            Console.WriteLine("\nНет сохранённых контактов.");
            return;
        }

        int index = 1;
        foreach (var contact in root.EnumerateArray())
        {
            var id = contact.GetProperty("id").GetInt32();
            var name = contact.GetProperty("name").GetString() ?? "";
            var phone = contact.GetProperty("phone").GetString() ?? "";
            var email = contact.GetProperty("email").GetString();
            var address = contact.GetProperty("address").GetString();

            Console.WriteLine($"{index++}. ID: {id} | {name} — {phone}");
            if (!string.IsNullOrEmpty(email))
                Console.WriteLine($"   Email: {email}");
            if (!string.IsNullOrEmpty(address))
                Console.WriteLine($"   Адрес: {address}");
            Console.WriteLine();
        }
    }
    else
    {
        Console.WriteLine($"Ошибка загрузки контактов: {response.StatusCode}");
    }
}

async Task UpdateContactAsync(HttpClient client, string baseUrl, string token)
{
    Console.WriteLine("\n Ваши контакты:");
    await GetContactsAsync(client, baseUrl, token);

    Console.Write("\nID контакта: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Неверный ID.");
        return;
    }

    Console.Write("Новое имя: ");
    var name = Console.ReadLine();
    Console.Write("Новый телефон (11 цифр): ");
    var phone = Console.ReadLine();

    if (string.IsNullOrEmpty(phone) || phone.Length != 11 || !phone.All(char.IsDigit))
    {
        Console.WriteLine(" Номер телефона должен содержать ровно 11 цифр.");
        return;
    }

    Console.Write("Новый email: ");
    var email = Console.ReadLine();
    Console.Write("Новый адрес: ");
    var address = Console.ReadLine();

    var request = new
    {
        Name = name ?? "",
        Phone = phone ?? "",
        Email = email ?? "",
        Address = address ?? ""
    };

    var json = JsonSerializer.Serialize(request);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    var httpRequest = new HttpRequestMessage(HttpMethod.Put, $"{baseUrl}/contacts/{id}")
    {
        Content = content
    };
    httpRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

    var response = await client.SendAsync(httpRequest);
    Console.WriteLine(response.IsSuccessStatusCode ? "Контакт обновлён!" : $"Ошибка: {response.StatusCode}");
    Console.WriteLine("\nКонтакты");
    await GetContactsAsync(client, baseUrl, token);
}

async Task DeleteContactAsync(HttpClient client, string baseUrl, string token)
{
    Console.WriteLine("\nВаши контакты:");
    await GetContactsAsync(client, baseUrl, token);

    Console.Write("\nID контакта: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Неверный ID.");
        return;
    }

    var httpRequest = new HttpRequestMessage(HttpMethod.Delete, $"{baseUrl}/contacts/{id}");
    httpRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

    var response = await client.SendAsync(httpRequest);
    Console.WriteLine(response.IsSuccessStatusCode ? "Контакт удалён!" : $"Ошибка: {response.StatusCode}");
    await GetContactsAsync(client, baseUrl, token);
}

async Task SearchContactsAsync(HttpClient client, string baseUrl, string token)
{
    Console.Write("Введите строку поиска: ");
    var query = Console.ReadLine()?.Trim() ?? "";

    var request = new { Query = query };
    var json = JsonSerializer.Serialize(request);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/contacts/search")
    {
        Content = content
    };
    httpRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

    var response = await client.SendAsync(httpRequest);
    if (response.IsSuccessStatusCode)
    {
        var jsonResp = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(jsonResp);
        var root = doc.RootElement;

        if (root.GetArrayLength() == 0)
        {
            Console.WriteLine("\nНичего не найдено.");
            return;
        }

        Console.WriteLine("\nРезультаты поиска:");
        int index = 1;
        foreach (var contact in root.EnumerateArray())
        {
            var id = contact.GetProperty("id").GetInt32();
            var name = contact.GetProperty("name").GetString() ?? "";
            var phone = contact.GetProperty("phone").GetString() ?? "";
            var email = contact.GetProperty("email").GetString();
            var address = contact.GetProperty("address").GetString();

            Console.WriteLine($"{index++}. ID: {id} | {name} — {phone}");
            if (!string.IsNullOrEmpty(email))
                Console.WriteLine($"   Email: {email}");
            if (!string.IsNullOrEmpty(address))
                Console.WriteLine($"   Адрес: {address}");
            Console.WriteLine();
        }
    }
    else
    {
        Console.WriteLine($"Ошибка поиска: {response.StatusCode}");
    }
}

async Task<string?> ChangePasswordAsync(HttpClient client, string baseUrl, string token)
{
    Console.Write("Старый пароль: ");
    var oldPass = Console.ReadLine();
    Console.Write("Новый пароль: ");
    var newPass = Console.ReadLine();

    var request = new { OldPassword = oldPass, NewPassword = newPass };
    var json = JsonSerializer.Serialize(request);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    var httpRequest = new HttpRequestMessage(HttpMethod.Patch, $"{baseUrl}/auth/changepassword")
    {
        Content = content
    };
    httpRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

    var response = await client.SendAsync(httpRequest);
    if (response.IsSuccessStatusCode)
    {
        var jsonResp = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(jsonResp);
        var newToken = doc.RootElement.GetProperty("token").GetString();
        Console.WriteLine("Пароль успешно изменён! Получен новый токен.");
        return newToken;
    }
    else
    {
        Console.WriteLine($"Ошибка смены пароля: {response.StatusCode}");
        return token;
    }
}

async Task GetHistoryAsync(HttpClient client, string baseUrl, string token)
{
    var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/history");
    httpRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    var response = await client.SendAsync(httpRequest);

    if (response.IsSuccessStatusCode)
    {
        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0)
        {
            Console.WriteLine("\nИстория запросов пуста.");
            return;
        }

        Console.WriteLine("\nИстория запросов:");
        int index = 1;
        foreach (var item in root.EnumerateArray())
        {
            var id = item.GetProperty("id").GetInt32();
            var action = item.GetProperty("action").GetString();
            var timestampStr = item.GetProperty("timestamp").GetString();

            string actionRu = action switch
            {
                "Register" => "Регистрация",
                "Login" => "Вход в систему",
                "AddContact" => "Добавление контакта",
                "ViewAllContacts" => "Просмотр всех контактов",
                "ViewContact" => "Просмотр контакта",
                "UpdateContact" => "Изменение контакта",
                "DeleteContact" => "Удаление контакта",
                "SearchContact" => "Поиск контакта",
                "ChangePassword" => "Смена пароля",
                _ => action ?? "Неизвестное действие"
            };

            if (DateTime.TryParse(timestampStr, out DateTime ts))
            {
                string time = ts.ToString("yyyy-MM-dd HH:mm:ss");
                Console.WriteLine($"{index++}. [{time}] {actionRu}");
            }
            else
            {
                Console.WriteLine($"{index++}. [—] {actionRu}");
            }
        }
        Console.WriteLine();
    }
    else
    {
        Console.WriteLine($"Ошибка загрузки истории: {response.StatusCode}");
    }
}

async Task ClearHistoryAsync(HttpClient client, string baseUrl, string token)
{
    var httpRequest = new HttpRequestMessage(HttpMethod.Delete, $"{baseUrl}/history");
    httpRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

    var response = await client.SendAsync(httpRequest);
    Console.WriteLine(response.IsSuccessStatusCode ? "История очищена!" : $"Ошибка: {response.StatusCode}");
    await GetHistoryAsync(client,baseUrl,token);
}