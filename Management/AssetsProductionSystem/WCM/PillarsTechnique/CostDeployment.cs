using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management.AssetsProductionSystem.WCM.PillarsTechnique
{
    class CostDeployment
    {

        int t_solar;
        int t_Tm;
        int t_Mm;
        int t_Sc;
        int t_O;
        int t_G;

        int t_effective;
        int t_theoric;

        int t_ideal_cycle;
        int t_operative;

        int t_defect_prod;
        int t_total_prod;

        CostDeployment(int t_solar, int t_Tm, int t_Mm, int t_Sc, int t_O, int t_G)
        {
            this.t_solar = t_solar;
            this.t_Tm = t_Tm;
            this.t_Mm = t_Mm;
            this.t_Sc = t_Sc;
            this.t_O = t_O;
            this.t_G = t_G;

            this.t_effective = t_solar - t_Tm - t_Mm - t_Sc - t_O - t_G;
            this.t_theoric = this.t_effective + t_O + t_G;
        }
        double CostWorkPhase(double Cs, int Ts, double Cl, int Tl) => Cs * Ts + Cl * Tl;
        double OEE(double A, double E, int Q) => A * E * Q;
        double A() => this.t_effective / this.t_theoric;
        double E(int T_ideal_cycle, int T_operative) => T_ideal_cycle / T_operative;
        double Q(int T_defect_prod, int T_total_prod) => 1 - T_defect_prod / T_total_prod;

        #region Steps
        void Step_One(BreakdownStructure Workbs)
        {
            BreakdownStructure Cost = new BreakdownStructure();

        }
        void Step_Two(string[] losses, string[] dipartment)
        {
            Matrix A = new Matrix(losses.Count, dipartment.Count);
        }
        void Step_Three(string[] losses_casual, string[] losses_resultant)
        {
            Matrix B = new Matrix(losses_casual.Count, losses_resultant.Count);
            BreakdownStructure losses;
        }
        void Step_Four(string[] losses, string[] processes)
        {
            string[] costs = new string[] { "manodopera_diretta", "manodopera_indiretta", "energia", "materiale_consumo", "manteriale_manutenzione" };
            Matrix C = new Matrix(losses.ToList().AddRange(processes), costs.Count);
        }
        void Step_Five(BreakdownStructure losses)
        {
            string[] Pillars = new string[] { };
            string[] KeyperfromanceIndex = new string[] { };
            double Impact = 0;
            double Cost = 0;
            double Easyness = 0;

            double ICE = Impact * Cost * Easyness;
        }
        void Step_Six()
        {
            string[] projects_To_reduce_losses = new string[] { };
        }
        void Step_Seven() { }
        #endregion
    }

}
