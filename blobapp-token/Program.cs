/*
Azure Instance Metadata Service (IMDS): This is a REST endpoint available to all IaaS VMs and Azure App Service instances created through Azure Resource Manager. 
The IP address 169.254.169.254 is a well-known, non-routable IP address that's only

Azure Storage: https://storage.azure.com/
Azure Key Vault: https://vault.azure.com/
Azure Resource Manager: https://management.azure.com/
Microsoft Graph: https://graph.microsoft.com/

*/
string tokenUri="http://169.254.169.254/metadata/identity/oauth2/token?api-version=2018-02-01&resource=https://storage.azure.com/";
HttpClient httpClient=new HttpClient();
httpClient.DefaultRequestHeaders.Add("Metadata","true");

HttpResponseMessage responseMessage=await httpClient.GetAsync(tokenUri);

string content=await responseMessage.Content.ReadAsStringAsync();

Console.WriteLine(content);