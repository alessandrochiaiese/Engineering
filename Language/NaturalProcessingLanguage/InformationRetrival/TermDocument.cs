using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Statistic.InformationRetrival
{
    class TermDocument
    {
        //some common local weighting functions
        //Binary            l_ij=1
        //TermFrequency     l_ij=t_ij
        //Log               l_ij=log(t_ij+1)
        //Augnorm           l_ij=(t_ij/max_i(t_ij)+1)/2
        //
        //
        //
        //some common global weighting functions
        //Binary            1
        //Normal            g_i=1/\sqtr(\sum_j(tf_ij^2))
        //GfIdf             g_i=gf_i/df_i
        //                      gf_i=total # times term i occurs in the whole collection
        //                           df_i= # documents in which term i occurs
        //Idf               g_i=log_2(n/(1+df_i))
        //Entropy           g_i=1+\sum_j(p_ij*log(p_ij)/log(n))     p_ij=tf_ij/gf_i
        //
        //                  a_ij=g_i*log(tf_ij+1)
        //
        //can be reduce data with SVD
        //can be visualize data using t-sne???
        //
        //
        //
    }
}
