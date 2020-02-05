using System.Web;
using System.Web.Optimization;

namespace kmaraszkiewicz.Site
{
	public class BundleConfig
	{
		// For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
		public static void RegisterBundles(BundleCollection bundles)
		{
			bundles.Add(new StyleBundle("~/bundles/style/main").Include(
					"~/Content/font.css",
					"~/Content/fontello.css",
					"~/Content/main.css",
					"~/Content/magnific-popup.css"
				));

			bundles.Add(new ScriptBundle("~/bundles/script/main").Include(
					"~/Scripts/jquery-1.9.1.min.js",
					"~/Scripts/jquery-migrate-1.2.1.js",
					"~/Scripts/jquery.easing.1.3.js",
					"~/Scripts/jquery.quicksand.js",
					"~/Scripts/jquery.scrollTo-min.js",
					"~/Scripts/slides.min.jquery.js",
					"~/Scripts/jquery.tweet.js",
					"~/Scripts/waypoints.js",
					"~/Scripts/jquery.parallax-1.1.3.js",
					"~/Scripts/jquery.ui.totop.min.js",
					"~/Scripts/jquery.simple-text-rotator.js",
					"~/Scripts/jquery.magnific-popup.js",
					"~/Scripts/script.js"
				));
		}
	}
}
