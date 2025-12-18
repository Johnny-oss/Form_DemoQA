using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Form_DemoQA.Pages
{
    public class PracticeFormPage
    {
        private readonly IWebDriver driver;

        public PracticeFormPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        //Variáveis
        private IWebElement FirstName => driver.FindElement(By.Id("firstName"));
        private IWebElement LastName => driver.FindElement(By.Id("lastName"));
        private IWebElement Email => driver.FindElement(By.Id("userEmail"));
        private IWebElement Mobile => driver.FindElement(By.Id("userNumber"));
        private IWebElement Subjects => driver.FindElement(By.Id("subjectsInput"));
        private IWebElement UploadPicture => driver.FindElement(By.Id("uploadPicture"));
        private IWebElement Address => driver.FindElement(By.Id("currentAddress"));
        private IWebElement SubmitButton => driver.FindElement(By.Id("submit"));
        private IWebElement DateInput => driver.FindElement(By.Id("dateOfBirthInput"));

        //Ações
        public void InsertName(string firstName, string lastName)
        {
            FirstName.SendKeys(firstName);
            LastName.SendKeys(lastName);
        }

        public void InsertEmail(string email)
        {
            Email.SendKeys(email);
        }

        public void SelectGender(string gender)
        {
            driver.FindElement(By.XPath($"//label[contains(text(),'{gender}')]")).Click();
        }

        public void InsertMobile(string mobile)
        {
            Mobile.SendKeys(mobile);
        }

        public void SelectDateOfBirth(string month, string year, string day)
        {
            DateInput.Click();

            new SelectElement(driver.FindElement(By.ClassName("react-datepicker__month-select")))
                .SelectByText(month);

            new SelectElement(driver.FindElement(By.ClassName("react-datepicker__year-select")))
                .SelectByText(year);

            driver.FindElement(By.XPath(
                $"//div[contains(@class,'react-datepicker__day') and text()='{day}' and not(contains(@class,'outside-month'))]"
            )).Click();
        }

        public void InsertSubject(string subject)
        {
            Subjects.SendKeys(subject);
            Subjects.SendKeys(Keys.Enter);
        }

        public void SelectHobby(string hobby)
        {
            driver.FindElement(By.XPath($"//label[contains(text(),'{hobby}')]")).Click();            
        }

        public void UploadImage(string imagePath)
        {
            UploadPicture.SendKeys(imagePath);
        }

        public void InsertAddress(string address)
        {
            Address.SendKeys(address);
        }

        public void SelectStateAndCity(string state, string city)
        {
            driver.FindElement(By.Id("react-select-3-input"))
                .SendKeys(state + Keys.Enter);

            driver.FindElement(By.Id("react-select-4-input"))
                .SendKeys(city + Keys.Enter);
        }

        public void Submit()
        {
            ((IJavaScriptExecutor)driver)
                .ExecuteScript("arguments[0].scrollIntoView(true);", SubmitButton);

            SubmitButton.Click();
        }

        private IJavaScriptExecutor Js => (IJavaScriptExecutor)driver;
                
        public void ScrollToHalfPage(int x)
        {
            Js.ExecuteScript($"window.scrollTo(0, document.body.scrollHeight / {x});");
        }        

        public void SetZoom(int percentage)
        {
            ((IJavaScriptExecutor)driver)
                .ExecuteScript($"document.body.style.zoom='{percentage}%'");
        }
    }
}
