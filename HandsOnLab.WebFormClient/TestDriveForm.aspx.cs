using HandsOnLab.WebFormClient.Models;
using HandsOnLab.WebFormClient.Services;
using System;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HandsOnLab.WebFormClient
{
    public partial class TestDriveForm : Page
    {
        private DealerServices _dealerService;
        private DealerCarServices _dealerCarService; 
        private VisitorServices _visitorService;
        private TestDriveServices _testDriveService;

        protected async void Page_Load(object sender, EventArgs e)
        {
            _dealerService = new DealerServices();
            _dealerCarService = new DealerCarServices(); 
            _visitorService = new VisitorServices();
            _testDriveService = new TestDriveServices();

            if (!IsPostBack)
            {
                await LoadDealers();
            }
        }

        private async Task LoadDealers()
        {
            try
            {
                var dealers = await _dealerService.GetDealers();
                ddlDealer.DataSource = dealers;
                ddlDealer.DataTextField = "DealerName";
                ddlDealer.DataValueField = "DealerId";
                ddlDealer.DataBind();
                ddlDealer.Items.Insert(0, new ListItem("-- Select Dealer --", ""));
            }
            catch (Exception ex)
            {
                ltMessage.Text = $"<div class='alert alert-danger'>Failed to load dealers: {ex.Message}</div>";
            }
        }

        private async Task LoadDealerCars(int dealerId)
        {
            try
            {
                var dealerCars = await _dealerCarService.GetCarsByDealerId(dealerId); 
                ddlDealerCar.DataSource = dealerCars;
                ddlDealerCar.DataTextField = "ModelName";
                ddlDealerCar.DataValueField = "DealerCarId";
                ddlDealerCar.DataBind();
                ddlDealerCar.Items.Insert(0, new ListItem("-- Select Car --", ""));
            }
            catch (Exception ex)
            {
                ltMessage.Text = $"<div class='alert alert-danger'>Failed to load cars: {ex.Message}</div>";
            }
        }

        protected async void ddlDealer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(ddlDealer.SelectedValue, out int dealerId))
            {
                await LoadDealerCars(dealerId);
            }
            else
            {
                ddlDealerCar.Items.Clear();
                ddlDealerCar.Items.Insert(0, new ListItem("-- Select Car --", ""));
            }
        }

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVisitorName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhone.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(ddlDealer.SelectedValue) ||
                    string.IsNullOrWhiteSpace(ddlDealerCar.SelectedValue) ||
                    string.IsNullOrWhiteSpace(txtDateTestDrive.Text))
                {
                    ltMessage.Text = "<div class='alert alert-warning'>Please complete all required fields.</div>";
                    return;
                }

                var visitorInsert = new VisitorInsert
                {
                    VisitorName = txtVisitorName.Text,
                    Gender = ddlGender.SelectedValue,
                    Phone = txtPhone.Text,
                    Email = txtEmail.Text,
                    CreatedDate = DateTime.Now
                };

                var visitor = await _visitorService.CreateVisitor(visitorInsert);

                var testDriveInsert = new TestDriveInsert
                {
                    VisitorId = visitor.VisitorId,
                    DealerCarId = int.Parse(ddlDealerCar.SelectedValue),
                    SalesPersonId = 1, // Dummy
                    DateTestDrive = DateTime.Parse(txtDateTestDrive.Text),
                    Status = "Pending",
                    Note = txtNote.Text
                };

                await _testDriveService.CreateTestDrive(testDriveInsert);

                ltMessage.Text = "<div class='alert alert-success'>Test drive request submitted successfully!</div>";
                ClearForm();
            }
            catch (Exception ex)
            {
                ltMessage.Text = $"<div class='alert alert-danger'>Error: {ex.Message}</div>";
            }
        }

        private void ClearForm()
        {
            txtVisitorName.Text = "";
            ddlGender.SelectedIndex = 0;
            txtPhone.Text = "";
            txtEmail.Text = "";
            ddlDealer.SelectedIndex = 0;
            ddlDealerCar.Items.Clear();
            ddlDealerCar.Items.Insert(0, new ListItem("-- Select Car --", ""));
            txtDateTestDrive.Text = "";
            txtNote.Text = "";
        }
    }
}
