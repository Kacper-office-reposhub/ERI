using ERI.Providers;
using System.Diagnostics;
using System.Text.RegularExpressions;


namespace ERI
{
	public static class Config
	{
		public static void InitEnova()
		{
			EnovaLoader.Instance.LoadDLL();
            EnovaLoader.Instance.Login(EnovaLoader.Instance.EnovaUser, EnovaLoader.Instance.EnovaPassword, EnovaLoader.Instance.EnovaFirma);
		}

		public static bool VerifyApiSchemaKey(string key, string scheme)
		{
			var result = scheme switch
			{
				"NuildIn" => true,
				"PlatinText" => true,
				"PassCrypt" => true,
				"Base64" => Config.IsBase64String(key),
				_ => false,
			};
			return result;
		}

		public static bool IsBase64String(this string s)
		{
			s = s.Trim();
			return (s.Length % 4 == 0) && Regex.IsMatch(s, @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);

		}

		public static class NetAclChecker
		{
			public static void AddAddress(string address)
			{
				AddAddress(address, Environment.UserDomainName, Environment.UserName);
			}

			public static void AddAddress(string address, string domain, string user)
			{
				string args = string.Format(@"http add urlacl url={0} user={1}\{2}", address, domain, user);

				ProcessStartInfo psi = new ProcessStartInfo("netsh", args);
				psi.Verb = "runas";
				psi.CreateNoWindow = true;
				psi.WindowStyle = ProcessWindowStyle.Hidden;
				psi.UseShellExecute = true;


				Process.Start(psi).WaitForExit();
			}
		}
	}
}
