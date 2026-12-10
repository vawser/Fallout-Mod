# Reference
Before editing mod content, read `.Claude/Plans/00_index.md`. It indexes the ParadoxScript, mod-convention and known-issue docs in that folder.
After changing mod script, run the static validator (`.Claude/Tools/PdxValidator`, see its README.md) before handing over.

# Limitation
Do not delete files or folders. Instead move them to the .Archive folder.
Do not create or force-push git commits.

# Tools
Create projects in the .Claude/Tools folder for temporary tools, rather than using the scratchpad.
Use C# when writing temporary tools, except when intructed to use other languages.

# Plans
Create planning and analysis markdown (.MD) files in the .Claude/Plans folder.

# Verification
Do not try to verify changes by launching the program. Pass to the user and tell them what to check for. 
If additional information is needed during this step, include temporary changes to print additional diagnostics to a log that the user can pass back.

# Process
If a decision is needed, ask one decision at a time, with 2 to 4 concrete options, one marked recommended, a short rationale each. Use the structured-choice tool if one is available; otherwise ask in one short message.
