using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Text;
using System.Threading;
using System.IO;
using System;
using OpenQA.Selenium.Support.UI;
using Form_DemoQA.Pages;
using Form_DemoQA.Components;
using Form_DemoQA.Helpers;

namespace Form_DemoQA
{    
    public class TestForm
    {

        private IWebDriver driver;        

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            driver.Navigate().GoToUrl("https://demoqa.com/automation-practice-form");
        }

        [TearDown]
        public void TearDown()
        {
            ScreenshotHelper.TakeScreenshot(
                driver,
                $"submit_{DateTime.Now:yyyyMMdd_HHmmss}.png"
            );
            driver.Quit();
        }

        [Test]
        public void StudentRegistrationTest()
        {
            var formPage = new PracticeFormPage(driver);
            var modal = new ModalResultComponent(driver);

            formPage.SetZoom(70);
            formPage.InsertName("João", "da Silva");
            formPage.InsertEmail("joao@email.com");
            formPage.ScrollToHalfPage(3);            

            formPage.SelectGender("Male");
            formPage.InsertMobile("9999999999");
            formPage.SelectDateOfBirth("October", "1990", "10");
            formPage.InsertSubject("Maths");
            formPage.SelectHobby("Sports");
                        
            string imagePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Resources",
                "Images",
                "yoda.jpg"
            );

            formPage.UploadImage(imagePath);

            formPage.InsertAddress("Rua dos Testes, 123");
            formPage.SelectStateAndCity("NCR", "Delhi");       
            
            formPage.Submit();           

            modal.ValidateModalIsDisplayed();
                        
            modal.AssertField("Student Name", "João da Silva");
            modal.AssertField("Student Email", "joao@email.com");
            modal.AssertField("Gender", "Male");
            modal.AssertField("Mobile", "9999999999");
            modal.AssertField("Date of Birth", "10 October,1990");
            modal.AssertField("Subjects", "Maths");
            modal.AssertField("Hobbies", "Sports");
            modal.AssertField("Picture", "yoda.jpg");
            modal.AssertField("Address", "Rua dos Testes, 123");
            modal.AssertField("State and City", "NCR Delhi");

        }
    }
}