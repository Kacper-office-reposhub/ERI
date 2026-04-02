using Soneta.Business;
using Soneta.Handel;
using Soneta.SrodkiTrwale;
using Soneta.Towary;

namespace ERI.Providers
{
	public class EnovaProvider : IDisposable
	{
		public EnovaProvider()
		{
            Session = EnovaLoader.Instance.CurrentLogin.CreateSession(false, false, "AgemitSkaner");
            HandelModule = Session.Get<HandelModule>();
		}
		private HandelModule HandelModule { get; set; }
        public SrodkiTrwaleModule STModule { get; private set; }
		public Session Session { get; private set; }

		public void Dispose()
		{
			Session?.Dispose();
		}

        public IEnumerable<Towar> GetTowary()
        {
            return HandelModule.Towary.Towary.AsQuery().AsEnumerable();
        }
    }
}
