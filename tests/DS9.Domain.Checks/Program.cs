using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var e=new Estimate(); e.Add("CONSULT",1,40m); e.Add("ITEM",2,19.95m); Check(e.Subtotal==79.90m); Check(e.Total(10)==71.91m); Reject(()=>e.Add("X",0,1)); Reject(()=>e.Add("X",1,-1)); Reject(()=>e.Total(101)); Check(e.Total(100)==0);
Console.WriteLine($"PASS: {passed} domain assertions");
