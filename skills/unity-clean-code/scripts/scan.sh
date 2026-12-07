#!/bin/sh
# Lists candidate Unity scripting smells in C# files, one per line:
#   path:line: [rule-id] code
# The output is a list of CANDIDATES found by text matching. Read the code
# around every hit before reporting it: a match is not a finding.
#
# Usage: scan.sh [root] [rule-regex]
#   root        defaults to Assets
#   rule-regex  only print rules whose id matches, e.g. 'per-frame|event'
# Env: SCAN_ALL=1  also scan Editor/, Plugins/, Tests/ and ThirdParty/ folders
# A per-rule count goes to stderr, so `scan.sh 2>&1 >/dev/null` gives the
# overview alone: start there on a large project, then filter by rule.
#
# POSIX sh + find + awk only. Reads files; never writes or changes them.
set -eu

root="${1:-Assets}"
only="${2:-.}"
if [ ! -d "$root" ]; then
  echo "scan.sh: no such directory: $root" >&2
  exit 2
fi

if [ "${SCAN_ALL:-0}" = "1" ]; then
  set -- "$root" -type f -name '*.cs'
else
  set -- "$root" -type f -name '*.cs' \
    ! -path '*/Editor/*' ! -path '*/Plugins/*' ! -path '*/Tests/*' ! -path '*/ThirdParty/*'
fi

find "$@" -print | LC_ALL=C sort | tr '\n' '\0' | xargs -0 awk -v only="$only" '
function report(rule, text) {
  count[rule]++
  if (rule !~ only) return
  t = text
  sub(/^[ \t]+/, "", t)
  if (length(t) > 120) t = substr(t, 1, 117) "..."
  printf "%s:%d: [%s] %s\n", FILENAME, FNR, rule, t
}
function flush_file() {
  if (cur == "" || subs == 0 || unsubs > 0) return
  count["event-no-unsubscribe"]++
  if ("event-no-unsubscribe" !~ only) return
  printf "%s:%d: [event-no-unsubscribe] %d subscription(s) (+= / AddListener), no -= / RemoveListener in this file\n", cur, firstsub, subs
}
FNR == 1 {
  flush_file()
  cur = FILENAME; subs = 0; unsubs = 0; firstsub = 0
  depth = 0; hot = ""; hotdepth = -1; pending = ""; incomment = 0; emptycand = 0; emptypend = 0
}
{
  code = $0
  # Drop comments (roughly): block comments, then line comments.
  if (incomment) {
    if (index(code, "*/") == 0) next
    sub(/^.*\*\//, "", code); incomment = 0
  }
  gsub(/\/\*[^*]*\*+([^\/*][^*]*\*+)*\//, "", code)
  if (index(code, "/*") > 0) { sub(/\/\*.*$/, "", code); incomment = 1 }
  sub(/[ \t]\/\/.*$/, "", code); sub(/^\/\/.*$/, "", code)
  if (code ~ /^[ \t]*$/) next

  # Enter a per-frame method: Update, LateUpdate, FixedUpdate, OnGUI.
  if (hot == "" && code ~ /(void|IEnumerator)[ \t]+(Update|LateUpdate|FixedUpdate|OnGUI)[ \t]*\([ \t]*\)/) {
    m = code; sub(/^.*(void|IEnumerator)[ \t]+/, "", m); sub(/[ \t]*\(.*$/, "", m)
    if (code ~ /=>/) { hot = m; hotdepth = -2 } else pending = m
  }
  opens = gsub(/\{/, "{", code); closes = gsub(/\}/, "}", code)
  if (pending != "" && opens > 0) { hot = pending; hotdepth = depth; pending = "" }

  if (hot != "") {
    if (code ~ /GetComponents?(InChildren|InParent)?[ \t]*[<(]/)                       report("getcomponent-per-frame", $0)
    if (code ~ /(GameObject\.Find|FindWithTag|FindGameObjectsWithTag|FindObjectOfType|FindObjectsOfType|FindFirstObjectByType|FindAnyObjectByType|FindObjectsByType)[ \t]*[<(]/) report("find-per-frame", $0)
    if (code ~ /Camera\.main/)                                                          report("camera-main-per-frame", $0)
    if (code ~ /new[ \t]+(List|Dictionary|HashSet|Queue|Stack|LinkedList)[ \t]*</)       report("alloc-per-frame", $0)
    if (code ~ /new[ \t]+[A-Za-z_][A-Za-z0-9_.]*[ \t]*\[/)                              report("alloc-per-frame", $0)
    if (code ~ /\.(Where|Select|SelectMany|OrderBy|OrderByDescending|GroupBy|Any|All|First|FirstOrDefault|Last|ToList|ToArray|ToDictionary|Sum|Max|Min|Count)[ \t]*\(/) report("linq-per-frame", $0)
    if (code ~ /\$"|"[ \t]*\+|\+[ \t]*"|string\.Format|\.ToString\(\)/)                 report("string-alloc-per-frame", $0)
    if (code ~ /Debug\.Log/)                                                            report("log-per-frame", $0)
    if (code ~ /\.(vertices|triangles|normals|tangents|uv|colors|materials|sharedMaterials)[^A-Za-z0-9_]/) report("array-copy-per-frame", $0)
    if (code ~ /(Resources\.Load|Shader\.Find|AddComponent|Instantiate|Destroy)[ \t]*[<(]/) report("heavy-call-per-frame", $0)
  }

  if (code ~ /\.tag[ \t]*[!=]=|[!=]=[ \t]*[A-Za-z_][A-Za-z0-9_.]*\.tag([^A-Za-z0-9_]|$)/) report("tag-string-compare", $0)
  if (code ~ /(SendMessage|SendMessageUpwards|BroadcastMessage)[ \t]*\(/)               report("send-message", $0)
  if (code ~ /(Invoke|InvokeRepeating|CancelInvoke|StartCoroutine|StopCoroutine)[ \t]*\([ \t]*"/) report("string-method-name", $0)
  if (code ~ /\.(SetFloat|SetInteger|SetInt|SetBool|SetTrigger|ResetTrigger|GetFloat|GetInteger|GetBool|SetColor|SetVector|SetTexture|SetMatrix|Play|CrossFade)[ \t]*\([ \t]*"/) report("string-property-id", $0)
  if (code ~ /FindObjectOfType|FindObjectsOfType/)                                      report("obsolete-find-api", $0)
  if (code ~ /Physics(2D)?\.(RaycastAll|SphereCastAll|BoxCastAll|CapsuleCastAll|OverlapSphere|OverlapBox|OverlapCapsule|CircleCastAll|OverlapCircleAll|OverlapBoxAll|OverlapAreaAll|OverlapPointAll|OverlapCapsuleAll)[ \t]*\(/) report("allocating-physics-query", $0)
  if (code ~ /async[ \t]+void/)                                                          report("async-void", $0)
  if (code ~ /yield[ \t]+return[ \t]+new[ \t]+WaitFor(Seconds|SecondsRealtime)[ \t]*\(/)        report("waitforseconds-alloc", $0)
  if (code ~ /DestroyImmediate[ \t]*\(/)                                                report("destroy-immediate", $0)

  # Empty Unity message: "void Update() { }" on one line, or "{" then "}" on the next code line.
  if (code ~ /void[ \t]+(Awake|Start|Update|LateUpdate|FixedUpdate|OnGUI)[ \t]*\([ \t]*\)[ \t]*\{[ \t]*\}/) report("empty-unity-message", $0)
  else if (emptycand && code ~ /^[ \t]*\}[ \t]*$/) { save = FNR; FNR = emptyline; report("empty-unity-message", emptytext); FNR = save }
  emptycand = 0
  if (code ~ /void[ \t]+(Awake|Start|Update|LateUpdate|FixedUpdate|OnGUI)[ \t]*\([ \t]*\)[ \t]*\{?[ \t]*$/) { emptycand = 1; emptyline = FNR; emptytext = $0 }
  else if (emptypend && code ~ /^[ \t]*\{[ \t]*$/) { emptycand = 1 }
  emptypend = (code ~ /void[ \t]+(Awake|Start|Update|LateUpdate|FixedUpdate|OnGUI)[ \t]*\([ \t]*\)[ \t]*$/)
  if (emptypend) emptycand = 0

  # Event subscriptions: method group, lambda or anonymous delegate on the right of +=.
  sub_line = 0
  if (code ~ /\+=[ \t]*([A-Za-z_][A-Za-z0-9_.]*[ \t]*;|\([^)]*\)[ \t]*=>|[a-z_][A-Za-z0-9_]*[ \t]*=>|delegate)/ && code !~ /\+=[ \t]*[0-9]/) sub_line = 1
  if (code ~ /\.AddListener[ \t]*\(/) sub_line = 1
  if (sub_line) { subs++; if (firstsub == 0) firstsub = FNR }
  if (code ~ /-=[ \t]*[A-Za-z_]/ || code ~ /\.(RemoveListener|RemoveAllListeners)[ \t]*\(/) unsubs++
  if (code ~ /(\+=|AddListener[ \t]*\()[ \t]*(\([^)]*\)|[a-z_][A-Za-z0-9_]*)[ \t]*=>/) report("lambda-subscription", $0)

  # Leave the per-frame method once its braces close.
  if (hot != "") {
    if (hotdepth == -2) hot = ""
    else { depth += opens - closes; if (depth <= hotdepth) { hot = ""; hotdepth = -1 }; next_done = 1 }
  }
  if (!next_done) depth += opens - closes
  next_done = 0
}
END {
  flush_file()
  total = 0
  for (r in count) { printf "%5d  %s\n", count[r], r > "/dev/stderr"; total += count[r] }
  printf "%5d  candidates in all. Read each one in context before reporting it.\n", total > "/dev/stderr"
}
'
