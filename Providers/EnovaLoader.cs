using Soneta.Business;
using Soneta.Business.App;
using Soneta.Start;
using Soneta.Tools;
using System.Reflection;

namespace ERI.Providers
{
	public sealed class EnovaLoader : IDisposable
	{
		private static volatile EnovaLoader instance;

        public static EnovaLoader Instance
		{
			get
			{
				if (instance == null)
				{
					if (instance == null)
						instance = new EnovaLoader();
				}
				return instance;
			}
		}

		public EnovaLoader()
		{
		}

		public void OnApplicationExit(object sender, EventArgs e)
		{
			Dispose();
		}

		private Login currentLogin;
		public Login CurrentLogin { get { return currentLogin; } }


        private Session session;
        public Session Session { get { return session; } }


        public string EnovaUser { get; set; }
		public string EnovaPassword { get; set; }
		public int Port { get; set; }
		public string EnovaFirma { get; set; }
		public string EnovaPath { get; set; }

        private bool isLoadedDLL = false;
        public bool LoadDLL()
        {
            if (isLoadedDLL) return true;
            try
            {
                Soneta.Start.Loader loader = new Loader();
                loader.WithUI = false;
                loader.WithExtra = false;
                loader.WithExtensions = false;

                string rootDirectory = EnovaPath;

                if (!string.IsNullOrEmpty(rootDirectory))
                {
                    Type typ = loader.GetType();
                    FieldInfo info = typ.GetField("assemblyPath", BindingFlags.Static | BindingFlags.NonPublic);
                    if (info != null)
                        info.SetValue(loader, rootDirectory);
                }
                loader.Load();
                isLoadedDLL = true;
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public bool Login(string userName, string password, string baza)
        {
            try
            {
                if (currentLogin == null || currentLogin.Operator == null)
                {
                    List<string> list = new List<string>();
                    foreach (var item in BusApplication.Instance)
                    {
                        list.Add(item.ToString());
                    }

                    Database database = BusApplication.Instance[baza];
                    currentLogin = database.Login(false, userName, password ?? "");
                    session = currentLogin.CreateSession(false, false);
                }
                return (currentLogin != null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool IsLogin { get { return CurrentLogin != null; } }

		public void Dispose()
		{
			if (currentLogin != null)
			{
				currentLogin.Dispose();
				currentLogin = null;
				CoreTools.FinishApplication();
			}
		}
	}
}
