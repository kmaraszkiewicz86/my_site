using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using kmaraszkiewicz.Database.Dependency;
using kmaraszkiewicz.Database.Core;
using kmaraszkiewicz.Database.Database;
using kmaraszkiewicz.Database.DTO;

namespace kmaraszkiewicz.Tests.Database
{
	/// <summary>
	/// Summary description for AboutUnitTest
	/// </summary>
	[TestClass]
	public class AboutUnitTest
	{
		private static IAboutService AboutService { get; set; }

		public AboutUnitTest()
		{
			AboutService = new AboutService();
		}

		#region Additional test attributes
		//
		// You can use the following additional attributes as you write your tests:
		//
		// Use ClassInitialize to run code before running the first test in the class
		[ClassInitialize()]
		public static void MyClassInitialize(TestContext testContext)
		{
			AboutService.Open();
		}
		//
		// Use ClassCleanup to run code after all tests in a class have run
		[ClassCleanup()]
		public static void MyClassCleanup()
		{
			AboutService.Close();
		}
		//
		// Use TestInitialize to run code before running each test 
		// [TestInitialize()]
		// public void MyTestInitialize() { }
		//
		// Use TestCleanup to run code after each test has run
		// [TestCleanup()]
		// public void MyTestCleanup() { }
		//
		#endregion

		[TestMethod]
		public void UpdateTestMethod()
		{
			var updateAbout = new AboutBasicDTO()
			{
				Email = "Email",
				JobPosition = "JobPosition1",
				LinkedInLink = "LinkedInLink",
				MainTitle = "MainTitle"
			};

			AboutService.UpdateBasic(updateAbout);
		}

		[TestMethod]
		public void GetTestMethod()
		{
			var aboutItem = AboutService.Get();

			Console.WriteLine(string.Format("MainTitle => {0}; JobPosition => {1}; LinkedInLink => {2}; Email => {3};",
				aboutItem.MainTitle, aboutItem.JobPosition, aboutItem.LinkedInLink, aboutItem.Email));
		}
	}
}
