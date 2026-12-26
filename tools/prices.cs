// Builds the PRICE table in index.html from the Kaggle file diamonds.csv (not in this repo; CDLA-Permissive 1.0):
// https://www.kaggle.com/datasets/hrokrin/the-largest-diamond-dataset-currely-on-kaggle
// PowerShell: Add-Type -Path tools\prices.cs; $d=[Fit]::Prep('diamonds.csv'); [Tab]::Test($d); [Tab]::Json($d)
using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Globalization;
public class Row{public string cut,col,cla,q,lab,fl,fancy;public double ct,p,l,w;public string key;}
public static class DP{
 static double D(string s){double v;return double.TryParse(s,NumberStyles.Any,CultureInfo.InvariantCulture,out v)?v:0;}
 public static List<Row> Load(string f){var L=File.ReadAllLines(f);var h=L[0].Split(',').ToList();Func<string,int> I=n=>h.IndexOf(n);int a=I("cut"),b=I("color"),c=I("clarity"),d=I("carat_weight"),e=I("cut_quality"),g=I("lab"),i=I("fluor_intensity"),j=I("fancy_color_dominant_color"),k=I("total_sales_price"),l=I("meas_length"),m=I("meas_width");
  var R=new List<Row>();int bad=0;foreach(var s in L.Skip(1)){var x=s.Split(',');if(x.Length!=h.Count){bad++;continue;}R.Add(new Row{cut=x[a],col=x[b],cla=x[c],ct=D(x[d]),q=x[e],lab=x[g],fl=x[i],fancy=x[j],p=D(x[k]),l=D(x[l]),w=D(x[m]),key=string.Join(",",x.Skip(1))});}
  Console.WriteLine("rows "+R.Count+" bad "+bad);return R;}
 public static double Med(IEnumerable<double> v){var a=v.OrderBy(x=>x).ToArray();return a.Length==0?double.NaN:a[a.Length/2];}
 static string C(IEnumerable<string> v){return string.Join("  ",v.GroupBy(x=>x).OrderByDescending(x=>x.Count()).Take(14).Select(x=>x.Key+":"+x.Count()));}
 static string Q(IEnumerable<double> v){var a=v.OrderBy(x=>x).ToArray();return string.Join(" ",new[]{0,.01,.05,.25,.5,.75,.95,.99,.99999}.Select(q=>a[(int)(a.Length*q)]));}
 public static void Profile(string f){var R=Load(f);Console.WriteLine("dup "+(R.Count-R.Select(r=>r.key).Distinct().Count()));
  Console.WriteLine("cut "+C(R.Select(r=>r.cut)));Console.WriteLine("col "+C(R.Select(r=>r.col)));Console.WriteLine("cla "+C(R.Select(r=>r.cla)));Console.WriteLine("q "+C(R.Select(r=>r.q)));Console.WriteLine("lab "+C(R.Select(r=>r.lab)));Console.WriteLine("fl "+C(R.Select(r=>r.fl)));Console.WriteLine("fancy "+C(R.Select(r=>r.fancy)));
  Console.WriteLine("ct "+Q(R.Select(r=>r.ct)));Console.WriteLine("price "+Q(R.Select(r=>r.p)));
  Console.WriteLine("median price, G-H VS, by weight band");double[][] B={new[]{.3,.35},new[]{.5,.55},new[]{.7,.75},new[]{.9,.95},new[]{1,1.05},new[]{1.5,1.6},new[]{2,2.1},new[]{3,3.3}};
  foreach(var s in R.Select(r=>r.cut).Distinct())Console.WriteLine(s+" "+string.Join(" ",B.Select(b=>{var v=R.Where(r=>r.cut==s&&r.ct>=b[0]&&r.ct<b[1]&&(r.col=="G"||r.col=="H")&&(r.cla=="VS1"||r.cla=="VS2")).Select(r=>r.p).ToList();return b[0]+":"+Med(v)+"("+v.Count+")";})));
  foreach(var l in new[]{"GIA","IGI","HRD"}){var v=R.Where(r=>r.cut=="Round"&&r.ct>=1&&r.ct<1.05&&r.col=="G"&&r.cla=="VS1"&&r.lab==l).Select(r=>r.p).OrderBy(x=>x).ToArray();Console.WriteLine("1ct round G VS1 "+l+" n="+v.Length+" "+string.Join(" ",v.Where((x,i)=>i%Math.Max(1,v.Length/12)==0)));}
 }}
public static class Fit{
 public static string[] SH={"Round","Cushion","Princess","Asscher","Heart","Pear","Radiant","Emerald","Oval","Marquise"};
 public static string[] CL={"IF","VVS1","VVS2","VS1","VS2","SI1","SI2","I1"};
 public static double[] E={.3,.4,.5,.7,.9,1,1.5,2,3,4.01};
 public class M{public double[] b;public double lo,hi,mid;public int[] n;}
 static int NP=1+1+9+7+9+1;
 static double[] X(int s,int c,int k,double ct,double lo){var x=new double[NP];x[0]=1;x[1]=Math.Log(ct/lo);if(c>0)x[1+c]=1;if(k>0)x[10+k]=1;if(s>0)x[17+s]=1;x[27]=(c-4.5)*(k-3.5)/10;return x;}
 public static int Bin(double ct){int i=0;while(ct>=E[i+1]-1e-9)i++;return i;}
 static double Dot(double[] a,double[] b){double t=0;for(int i=0;i<a.Length;i++)t+=a[i]*b[i];return t;}
 static double[] Solve(double[,] A,double[] y){int n=y.Length;for(int i=0;i<n;i++){A[i,i]+=1e-3;}for(int i=0;i<n;i++){int p=i;for(int r=i+1;r<n;r++)if(Math.Abs(A[r,i])>Math.Abs(A[p,i]))p=r;for(int j=0;j<n;j++){var t=A[i,j];A[i,j]=A[p,j];A[p,j]=t;}{var t=y[i];y[i]=y[p];y[p]=t;}for(int r=i+1;r<n;r++){double f=A[r,i]/A[i,i];if(f==0)continue;for(int j=i;j<n;j++)A[r,j]-=f*A[i,j];y[r]-=f*y[i];}}var x=new double[n];for(int i=n-1;i>=0;i--){double s=y[i];for(int j=i+1;j<n;j++)s-=A[i,j]*x[j];x[i]=s/A[i,i];}return x;}
 public class O{public int s,c,k;public double ct,y;public bool test;}
 public static List<O> Prep(string f){var R=DP.Load(f);var seen=new HashSet<string>();var o=new List<O>();int h=0;foreach(var r in R){int s=Array.IndexOf(SH,r.cut),c="DEFGHIJKLM".IndexOf(r.col),k=Array.IndexOf(CL,r.cla);if(r.col.Length!=1||s<0||c<0||k<0||r.fancy!="unknown"||r.ct<.3||r.ct>4||r.p<=0||r.q=="Fair"||r.q=="Good"||!seen.Add(r.key))continue;h++;o.Add(new O{s=s,c=c,k=k,ct=r.ct,y=Math.Log(r.p),test=(h*2654435761L%100)<20});}Console.WriteLine("used "+o.Count);return o;}
 public static M[] Train(List<O> d){var m=new M[E.Length-1];System.Threading.Tasks.Parallel.For(0,m.Length,i=>{var v=d.Where(o=>Bin(o.ct)==i).ToList();var xs=v.Select(o=>X(o.s,o.c,o.k,o.ct,E[i])).ToList();var w=v.Select(o=>1.0).ToArray();double[] b=null;for(int it=0;it<8;it++){var A=new double[NP,NP];var y=new double[NP];for(int q=0;q<xs.Count;q++){var x=xs[q];for(int a=0;a<NP;a++){if(x[a]==0)continue;y[a]+=w[q]*x[a]*v[q].y;for(int c=0;c<NP;c++)A[a,c]+=w[q]*x[a]*x[c];}}b=Solve(A,y);for(int q=0;q<xs.Count;q++){double r=Math.Abs(v[q].y-Dot(xs[q],b));w[q]=r<.15?1:.15/r;}}
   var res=v.Select((o,q)=>o.y-Dot(xs[q],b)).OrderBy(z=>z).ToArray();m[i]=new M{b=b,lo=res[(int)(res.Length*.1)],mid=res[res.Length/2],hi=res[(int)(res.Length*.9)],n=Enumerable.Range(0,10).Select(s=>v.Count(o=>o.s==s)).ToArray()};});return m;}
 public static double P(M[] m,int s,int c,int k,double ct){int i=Bin(ct);return Dot(X(s,c,k,ct,E[i]),m[i].b)+m[i].mid;}
 static void Rep(string n,IEnumerable<O> t,M[] m){var L=t.ToList();if(L.Count<5){Console.WriteLine(n+" n="+L.Count);return;}var e=L.Select(o=>o.y-P(m,o.s,o.c,o.k,o.ct)).ToArray();double cov=L.Where((o,i)=>{var b=m[Bin(o.ct)];return e[i]>=b.lo-b.mid&&e[i]<=b.hi-b.mid;}).Count()/(double)L.Count;Console.WriteLine("{0,-10} n={1,6} typical miss {2,5:P1}  bias {3,6:P1}  in range {4:P0}",n,L.Count,DP.Med(e.Select(z=>Math.Abs(Math.Exp(z)-1))),Math.Exp(DP.Med(e))-1,cov);}
 public static void Test(List<O> d){var m=Train(d.Where(o=>!o.test).ToList());var t=d.Where(o=>o.test).ToList();Rep("ALL",t,m);for(int s=0;s<10;s++)Rep(SH[s],t.Where(o=>o.s==s),m);for(int i=0;i<m.Length;i++)Rep(E[i]+"ct",t.Where(o=>Bin(o.ct)==i),m);for(int c=0;c<10;c++)Rep("DEFGHIJKLM".Substring(c,1),t.Where(o=>o.c==c),m);for(int k=0;k<8;k++)Rep(CL[k],t.Where(o=>o.k==k),m);Rep("D-IF",t.Where(o=>o.c==0&&o.k==0),m);Rep("1ct+ D-IF",t.Where(o=>o.c==0&&o.k==0&&o.ct>=1),m);Rep("K-M SI/I1",t.Where(o=>o.c>6&&o.k>4),m);}
 public static M[] Final(List<O> d){var m=Train(d);int bc=0,bk=0,bw=0;string ex="";double wc=0,wk=0,ww=0;for(int s=0;s<10;s++)for(int q=6;q<=60;q++)for(int c=0;c<10;c++)for(int k=0;k<8;k++){double ct=q*.05,p=P(m,s,c,k,ct);if(c<9){double z=P(m,s,c+1,k,ct)-p;if(z>0){bc++;if(z>wc){wc=z;ex=SH[s]+ct+"DEFGHIJKLM"[c]+CL[k];}}}if(k<7){double z=P(m,s,c,k+1,ct)-p;if(z>0){bk++;wk=Math.Max(wk,z);}}if(q<60){double z=p-P(m,s,c,k,ct+.05);if(z>0){bw++;ww=Math.Max(ww,z);}}}Console.WriteLine("steps that go the wrong way: colour "+bc+" (max "+wc.ToString("P1")+" "+ex+") clarity "+bk+" (max "+wk.ToString("P1")+") weight "+bw+" (max "+ww.ToString("P1")+") of 44000 each");
  Console.WriteLine("counts by shape per band");for(int i=0;i<m.Length;i++)Console.WriteLine(E[i]+": "+string.Join(" ",m[i].n)+"  range "+(Math.Exp(m[i].lo-m[i].mid)-1).ToString("P0")+" .. +"+(Math.Exp(m[i].hi-m[i].mid)-1).ToString("P0"));
  foreach(var ct in new[]{.5,.95,1,2,3})Console.WriteLine("round G VS1 "+ct+" -> "+Math.Exp(P(m,0,3,3,ct)).ToString("0"));return m;}
}
public static class Tab{
 // T[bin,colour,clarity] = log price of a round at the bottom of the band; S = slope; H = shape offset; W = how much wider the range is for a colour/clarity
 public static double[,,] T;public static double[] S;public static double[,] H,W;public static Fit.M[] m;
 public static double P(int s,int c,int k,double ct){int i=Fit.Bin(ct);return T[i,c,k]+S[i]*Math.Log(ct/Fit.E[i])+H[i,s];}
 public static double Pm(int s,int c,int k,double ct){double b=-1;for(int q=6;q*.05<=ct+1e-9;q++)b=Math.Max(b,P(s,c,k,q*.05));return Math.Max(b,P(s,c,k,ct));}
 static double Qt(List<double> v,double q){v.Sort();return v[Math.Min(v.Count-1,(int)(v.Count*q))];}
 public static void Build(List<Fit.O> d){m=Fit.Train(d);int B=m.Length;T=new double[B,10,8];S=new double[B];H=new double[B,10];W=new double[10,8];
  for(int s=1;s<10;s++){double a=0,n=0;for(int i=0;i<B;i++){a+=m[i].n[s]*m[i].b[17+s];n+=m[i].n[s];}for(int i=0;i<B;i++)H[i,s]=(m[i].n[s]*m[i].b[17+s]+40*a/n)/(m[i].n[s]+40);}
  for(int i=0;i<B;i++){S[i]=Math.Max(0,m[i].b[1]);for(int c=0;c<10;c++)for(int k=0;k<8;k++)T[i,c,k]=m[i].b[0]+m[i].mid+(c>0?m[i].b[1+c]:0)+(k>0?m[i].b[10+k]:0)+m[i].b[27]*(c-4.5)*(k-3.5)/10;}
  foreach(var g in d.GroupBy(o=>Fit.Bin(o.ct)*100+o.c*10+o.k).ToList()){int i=g.Key/100,c=g.Key/10%10,k=g.Key%10;var v=g.Select(o=>o.y-P(o.s,o.c,o.k,o.ct)).ToList();T[i,c,k]+=Qt(v,.5)*v.Count/(v.Count+25.0);}
  for(int i=0;i<B;i++)for(int it=0;it<200;it++){for(int c=0;c<10;c++)for(int k=0;k<7;k++){double e=T[i,c,k+1]-T[i,c,k]+.004;if(e>0){T[i,c,k]+=e/2;T[i,c,k+1]-=e/2;}}for(int k=0;k<8;k++)for(int c=0;c<9;c++){double e=T[i,c+1,k]-T[i,c,k]+.004;if(e>0){T[i,c,k]+=e/2;T[i,c+1,k]-=e/2;}}}
  foreach(var g in d.GroupBy(o=>o.c*10+o.k)){var v=g.Select(Sc).ToList();int n=v.Count;W[g.Key/10,g.Key%10]=(n*Qt(v,.8)+100)/(n+100);}
 }
 static double Lo(int i){return m[i].mid-m[i].lo;}static double Hi(int i){return m[i].hi-m[i].mid;}
 static double Sc(Fit.O o){double e=o.y-Pm(o.s,o.c,o.k,o.ct);int i=Fit.Bin(o.ct);return e>0?e/Hi(i):-e/Lo(i);}
 static void Rep(string n,IEnumerable<Fit.O> t){var L=t.ToList();var e=L.Select(o=>o.y-Pm(o.s,o.c,o.k,o.ct)).ToList();Console.WriteLine("{0,-10} n={1,6} miss {2,5:P1} bias {3,6:P1} in range {4:P0}",n,L.Count,DP.Med(e.Select(z=>Math.Abs(Math.Exp(z)-1))),Math.Exp(DP.Med(e))-1,L.Count(o=>Sc(o)<=W[o.c,o.k])/(double)L.Count);}
 public static void Test(List<Fit.O> d){Build(d.Where(o=>!o.test).ToList());var t=d.Where(o=>o.test).ToList();Rep("ALL",t);for(int s=0;s<10;s++)Rep(Fit.SH[s],t.Where(o=>o.s==s));Rep("3ct",t.Where(o=>o.ct>=3));Rep("D",t.Where(o=>o.c==0));Rep("M",t.Where(o=>o.c==9));Rep("IF",t.Where(o=>o.k==0));Rep("I1",t.Where(o=>o.k==7));Rep("D-IF",t.Where(o=>o.c==0&&o.k==0));Rep("1ct+ D-IF",t.Where(o=>o.c==0&&o.k==0&&o.ct>=1));Rep("K-M SI/I1",t.Where(o=>o.c>6&&o.k>4));}
 static string N(double x){return Math.Round(x*1000).ToString("0");}
 public static string Json(List<Fit.O> d){Build(d);int bad=0;for(int s=0;s<10;s++)for(int q=6;q<=60;q++)for(int c=0;c<10;c++)for(int k=0;k<8;k++){double p=Pm(s,c,k,q*.05);if(c<9&&Pm(s,c+1,k,q*.05)>p+1e-9)bad++;if(k<7&&Pm(s,c,k+1,q*.05)>p+1e-9)bad++;if(q<60&&Pm(s,c,k,q*.05+.05)<p-1e-9)bad++;}Console.WriteLine("wrong-way steps "+bad);
  foreach(var ct in new[]{.5,.95,1,1.5,2,3})Console.WriteLine("round G VS1 "+ct+" "+Math.Exp(Pm(0,3,3,ct)).ToString("0"));Console.WriteLine("oval H SI1 1.5 "+Math.Exp(Pm(8,4,5,1.5)));
  int[] map={0,1,2,3,4,5,6,7,8,9};var R=Enumerable.Range(0,m.Length);
  return "{e:["+string.Join(",",Fit.E.Take(m.Length).Select(x=>x.ToString(CultureInfo.InvariantCulture)))+"],t:["+string.Join(",",R.Select(i=>"["+string.Join(",",Enumerable.Range(0,80).Select(j=>N(T[i,j/8,j%8])))+"]"))+"],s:["+string.Join(",",R.Select(i=>N(S[i])))+"],h:["+string.Join(",",R.Select(i=>"["+string.Join(",",map.Select(s=>N(H[i,s])))+"]"))+"],w:["+string.Join(",",Enumerable.Range(0,80).Select(j=>N(W[j/8,j%8])))+"],lo:["+string.Join(",",R.Select(i=>N(Lo(i))))+"],hi:["+string.Join(",",R.Select(i=>N(Hi(i))))+"],n:["+string.Join(",",R.Select(i=>"["+string.Join(",",m[i].n)+"]"))+"]}";}
}
