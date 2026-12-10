# print keys opening blocks at depth MAXD (default 0)
BEGIN{if(MAXD=="")MAXD=0}
FNR==1{d=0}
{ code=$0; sub(/#.*/,"",code)
  s=code
  while(length(s)>0){
    if(match(s,/^[ \t]*[A-Za-z0-9_.\-:']+[ \t]*=[ \t]*\{/)){ k=s; sub(/^[ \t]*/,"",k); sub(/[ \t]*=.*/,"",k); if(d==MAXD) out=out k " "; d++; s=substr(s,RLENGTH+1); continue }
    c=substr(s,1,1); if(c=="{")d++; else if(c=="}")d--; s=substr(s,2)
  }
}
ENDFILE{ if(out!="") print FILENAME": "out; out=""}
