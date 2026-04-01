using Management;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management
{
    public class WorldClassManufacturing
    {
        string[] technicial_pillars = 
            {
            "Safety",
            "CostDeployment",
            "WorkplaceOrganization",
            "Maintenance",
            "AutonomousMaintenance",
            "ProfessionalMaintenance",
            "QualityControllMaintenance",
            "QualityControlProblemSolving",
            "LogisticCustomerSatisfaction",
            "PeopleDevelopment" };
        string[] management_pillars = { "Route of WCM", "Level of Detail", "Level of quality", "commitment of organization",
            "Allocation of Highly Qualified Personal", "", "", "", "", "", "", "", "", "", };
        interface iPillar
        {

            #region Steps
            void Step_Zero();
            void Step_One();
            void Step_Two();
            void Step_Three();
            void Step_Four();
            void Step_Five();
            void Step_Six();
            void Step_Seven();
            #endregion
        }
    }
}
