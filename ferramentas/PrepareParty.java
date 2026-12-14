// Initial targeted analysis in a NEW working project; entry/end/unwind from PE .pdata.
//@category Analysis
import ghidra.app.script.GhidraScript;
import java.nio.file.*;
import java.util.*;
import ghidra.program.model.address.*;
import ghidra.program.model.listing.*;
public class PrepareParty extends GhidraScript {
    public void run() throws Exception {
        int created=0;
        for(String line:Files.readAllLines(Paths.get(getScriptArgs()[0]))) {
            monitor.checkCancelled(); String[] f=line.split("\t");
            Address entry=toAddr(f[0]); Address end=toAddr(f[1]);
            if(entry.compareTo(end)>=0)throw new IllegalArgumentException(line);
            if(getFunctionAt(entry)==null && disassemble(entry)) {
                if(createFunction(entry,null)!=null)created++;
            }
        }
        println("PDATA_JUSTIFIED_FUNCTIONS_CREATED="+created);
    }
}
