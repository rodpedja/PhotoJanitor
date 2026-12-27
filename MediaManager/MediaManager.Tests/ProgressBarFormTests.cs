using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MediaManager.Tests
{
    [TestClass]
    public class ProgressBarFormTests
    {
        [TestMethod]
        public void Closing_the_window_while_running_cancels_instead_of_closing()
        {
            Sta.Run(() =>
            {
                using (var form = new ProgressBarForm())
                {
                    var cancelRequests = 0;
                    form.CancelRequested += (s, e) => cancelRequests++;
                    form.Start("Media Manager", "{0} % completed", "Cancel", "Cancelling...");
                    form.Show();

                    form.Close();
                    form.Close();

                    Assert.IsTrue(form.Visible);
                    Assert.AreEqual(1, cancelRequests);

                    form.Finish();

                    Assert.IsFalse(form.Visible);
                }
            });
        }
    }
}
