// Read-only discovery of string references. Does not create functions or data.
//@category Analysis
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.*;
import ghidra.program.model.symbol.*;
import ghidra.program.model.address.*;
import java.io.*;
import java.util.*;
import java.util.regex.*;
public class DiscoverParty extends GhidraScript {
    public void run() throws Exception {
        File out=new File(getScriptArgs()[0]); out.mkdirs();
        Pattern p=Pattern.compile("(?i)(CECTeam|DlgTeam|team[_ ]?(leader|member|invite|kick|leave)|party|captain|kickout|remont|evict)");
        Set<Address> funcs=new TreeSet<>();
        try(PrintWriter w=new PrintWriter(new File(out,"anchors.tsv"),"UTF-8")) {
            w.println("string_address\ttext\tref_from\tfunction");
            DataIterator it=currentProgram.getListing().getDefinedData(true);
            while(it.hasNext()) {
                monitor.checkCancelled(); Data d=it.next(); Object v=d.getValue();
                if(!(v instanceof String) || !p.matcher((String)v).find()) continue;
                String text=((String)v).replace('\t',' ').replace('\n',' ');
                Reference[] refs=getReferencesTo(d.getAddress());
                if(refs.length==0) w.println(d.getAddress()+"\t"+text+"\t-\t-");
                for(Reference r:refs) {
                    Function f=getFunctionContaining(r.getFromAddress());
                    w.println(d.getAddress()+"\t"+text+"\t"+r.getFromAddress()+"\t"+(f==null?"-":f.getEntryPoint()));
                    if(f!=null) funcs.add(f.getEntryPoint());
                }
            }
        }
        try(PrintWriter w=new PrintWriter(new File(out,"targets.txt"),"UTF-8")) {
            for(Address a:funcs)w.println(a);
        }
        println("PARTY_DISCOVERY_FUNCTIONS="+funcs.size());
    }
}
