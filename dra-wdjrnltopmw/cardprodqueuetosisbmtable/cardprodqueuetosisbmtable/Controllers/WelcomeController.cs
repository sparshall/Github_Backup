using cardprodqueuetosisbmtable.Options;
using EA.TaskRunner.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Net;

namespace cardprodqueuetosisbmtable.Controllers
{

    // The welcome controller and message is intended to be fully
    // self contained. We want to have this displayed as part of the 
    // DRA start up but we do not to include seprate views folder
    // and other parts of the MVC pattern. 


    public class WelcomeDetails
    {
        public string Title { get; set; } = "Data Relay Application Name";
        public string Description { get; set; } = "Simple DRA Template";
        public string Message { get; set; } = "This is the data relay application use summary. " +
                                              "This is the DRA template project.";
        public string Environment { get; set; } = "Production";
        public string Footer { get; set; } = "Supported by Washington University in St. Louis - Enterprise Applications";
        public string ServiceNow { get; set; } = "Domain_Group";
        public List<string> MenuItems { get; set; } = new List<string>()
        {
            "<a href='/api/dra1/help' title='Display Simple DRA Status'>Status</a> - display basic DRA Status",
            "<a href='/swagger' title='Navigate to the Swagger UI'>Swagger</a> - open the Swagger UI",
             "<a href='https://machinedata.wustl.edu' target=\"_blank\" title='Open New Splunk Tab'>Splunk</a> - open splunk in a new tab"

        };
        public string Style { get; set; } =
            "<style>" +
            "body { --text-color: #eee; --bkg-color: #121212;} " +
            "body.light-theme { --text-color: #222; --bkg-color: #fff; } " +
            "* {font-family: Arial, Helvetica, sans-serif;} " +
            "body { background: var(--bkg-color);}" +
            "ul, h1,h2,h3,h4,h5,h6, p { color: var(--text-color);} " +
            "table, th, td { color: var(--text-color); " +
            "padding: 10px; border: none var(--text-color); " +
            "border-collapse: collapse;}" +
            "a:link {color: green;} a:visited {color: green;}" +
            "</style>";

        public EATaskStatus EATaskStatus { get; set; } = new();
    }

    [ApiExplorerSettings(IgnoreApi = true)]
    public class WelcomeController : Controller
    {
        private readonly DRATaskOptions _dRATaskOptions;
        private readonly DRAController _draController;

        public WelcomeController(IOptions<DRATaskOptions> dRATaskOptions, DRAController draController)
        {
            _dRATaskOptions = dRATaskOptions?.Value ?? throw new ArgumentNullException (nameof(dRATaskOptions));
            _draController = draController ?? throw new ArgumentNullException(nameof(draController));
        }

        [EnableCors("CORSPolicy")]
        [Route("/")]
        [HttpGet]
        public ContentResult Index()
        {
            return CreateWelcomeMessage(_draController.Help());
        }


        private string InfoTable(WelcomeDetails details)
        {
            string fcolor = "green";

            if (details.Environment.ToLower().Contains("test")) fcolor = "yellow";
            if (details.Environment.ToLower().Contains("prod")) fcolor = "red";


            return
                "<div> <table>" +
                "<tr>" +
                $"<td align=\"center\" colspan=\"2\" style =\"font-size:16px\">{details.Title}<p style=\"font-size:13px\">{details.Description}</p></td>" +
                "</tr>" +
                "<tr>" +
                "<th align=\"left\" style=\"font-size:12px\">UTC:</th>" +
                $"<td  align=\"left\" style=\"font-size:12px\">{DateTime.UtcNow:g}</td>" +
                "</tr>" +
                "<tr>" +
                $"<th  align=\"left\" style=\"font-size:12px\">System Time:</th>" +
                $"<td  align=\"left\" style=\"font-size:12px\">{DateTime.Now:g}</td>" +
                "</tr>" +
                "</tr>" +
                "<tr>" +
                $"<th  align=\"left\" style=\"font-size:14px\">Environment:</th>" +
                $"<td align=\"left\" style=\"font-size:14px\"> <font color={fcolor}>{details.Environment}</font></td>" +
                "</tr>" +
                "<tr>" +
                $"<th a align =\"left\" style=\"font-size:14px\">Run ID:</th>" +
                $"<td  align=\"left\" style=\"font-size:14px\"> <font color=\"Cyan\">{details.EATaskStatus.LastRunId}</font></td>" +
                "</tr>" +
                "<tr>" +
                $"<th  align =\"left\" style=\"font-size:12px\">Running:</th>" +
                $"<th  align =\"left\" style=\"font-size:12px\">Last Run:</th>" +
                "</tr>" +
                "<tr>" +
                $"<td align=\"left\" style=\"font-size:12px\"> <font color=\"Yellow\">{details.EATaskStatus.IsRunningRightNow.ToString()}</font></td>" +
                $"<td align=\"left\" style=\"font-size:12px\"> <font color=\"Yellow\">{details.EATaskStatus.LastRunTime.ToLocalTime().ToString()}</font></td>" +
                "</tr>" +
                "</table> </div>";
        }

        private string UnOrderedListHTML(WelcomeDetails details)
        {

            string output = string.Empty;

            foreach (string item in details.MenuItems)
            {
                output = output + $"<li>{item}</li>";
            }

            return "<div> <ul style=\"font-size:12px\">" + output + "</ul> </div>";

        }

        private ContentResult CreateWelcomeMessage(EATaskStatus status)
        {
            string WelcomeHTML = string.Empty;
            var welcomeDetails = new WelcomeDetails();

            welcomeDetails.Title = _dRATaskOptions.TaskID;
            welcomeDetails.Description = _dRATaskOptions.TaskDescription;
            welcomeDetails.Environment = _dRATaskOptions.Environment;
            welcomeDetails.Message = _dRATaskOptions.Message;
            welcomeDetails.ServiceNow = _dRATaskOptions.AssignmentGroup;
            welcomeDetails.EATaskStatus = status;

            WelcomeHTML =
                    "<html> <hr>" +
                    welcomeDetails.Style +
                    InfoTable(welcomeDetails) +
                    "<p style=\"font-size:13px\">" + welcomeDetails.Message + "</p>" +
                    "<p style=\"font-size:12px\">" + UnOrderedListHTML(welcomeDetails) + " </p> <br /> " +
                    $"<hr /> <p style=\"font-size:12px\"> {welcomeDetails.Footer} <br />" +
                    $"Service Now Assignment Group: <font color=\"yellow\"> {welcomeDetails.ServiceNow} </font> </p>" +
                    "</html>";


            return new ContentResult
            {
                ContentType = "text/html",
                StatusCode = (int)HttpStatusCode.OK,
                Content = WelcomeHTML
            };
        }

    }
}