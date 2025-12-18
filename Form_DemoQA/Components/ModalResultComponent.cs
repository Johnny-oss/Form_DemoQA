using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using NUnit.Framework;


namespace Form_DemoQA.Components
{
    public class ModalResultComponent
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public ModalResultComponent(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private IWebElement ModalTitle =>
             wait.Until(d =>
                 d.FindElement(By.Id("example-modal-sizes-title-lg"))
             );

        private IWebElement Table =>
            wait.Until(d =>
                d.FindElement(By.ClassName("table-responsive"))
            );

        public void ValidateModalIsDisplayed()
        {
            Assert.That(ModalTitle.Displayed, Is.True, "O modal de sucesso não foi exibido.");
        }

        public string GetFieldValue(string fieldName)
        {
            return Table.FindElement(
                By.XPath($".//td[text()='{fieldName}']/following-sibling::td")
            ).Text;
        }

        public void AssertField(string fieldName, string expectedValue)
        {
            string actualValue = GetFieldValue(fieldName);
            Assert.That(actualValue, Is.EqualTo(expectedValue),
                $"Valor incorreto para o campo '{fieldName}'.");
        }
    }
}
