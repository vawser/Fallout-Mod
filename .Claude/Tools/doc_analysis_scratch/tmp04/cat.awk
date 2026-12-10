# Parse top-level blocks: name = { ... } ; collect $PARAM$ ; capture preceding comment
FNR==1 { depth=0; lastc="" ; fname=FILENAME; sub(/.*\//,"",fname)}
{
  line=$0
  # strip comments for brace counting
  code=line; cpos=index(code,"#"); comment=""
  if(cpos>0){comment=substr(code,cpos+1); code=substr(code,1,cpos-1)}
  if(depth==0){
    if(match(code,/^[ \t]*[A-Za-z0-9_.\-]+[ \t]*=[ \t]*\{/)){
      n=code; sub(/^[ \t]*/,"",n); sub(/[ \t]*=.*/,"",n); cur=n; params=""; desc=lastc; nl=FNR
      delete seen
    } else if (comment!="" && code ~ /^[ \t]*$/) { c=comment; gsub(/^[ \t#-]+|[ \t]+$/,"",c); if(c!="") lastc=c }
    else if (code !~ /^[ \t]*$/) lastc=""
  }
  if(cur!=""){
    s=line
    while(match(s,/\$[A-Za-z0-9_]+(\|[^$]*)?\$/)){ p=substr(s,RSTART+1,RLENGTH-2); sub(/\|.*/,"",p); if(!(p in seen)){seen[p]=1; params=params (params==""?"":",") p}; s=substr(s,RSTART+RLENGTH)}
  }
  o=gsub(/\{/,"{",code); c2=gsub(/\}/,"}",code); depth+=o-c2
  if(cur!="" && depth==0){ printf "%s\t%s\t%d\t%s\t%s\n", cur, fname, nl, params, desc; cur=""; lastc="" }
}
