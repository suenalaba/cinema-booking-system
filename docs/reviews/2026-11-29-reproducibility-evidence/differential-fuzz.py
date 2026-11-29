import random, subprocess, sys
P, D = sys.argv[1], sys.argv[2]
r = random.Random(20261129)
tok = ["hall","HALL","add-movie","movies","add-showing","showings","seats","book","cancel","booking","bookings","help","exit","x",""]
nums = ["0","1","3","26","27","30","31","600","601","007","-1","1.5","99999999999999999999","","abc"]
titles = ['Up','"Star Wars"','"up"','"a"b"','""','"' + 'x'*100 + '"','"' + 'y'*101 + '"','é','"a | b"']
ids = ["M1","m2","S1","s2","B1","b2","S0","S01","Q1",""]
dates = ["2026-12-01 10:00","2026-12-01 11:36","2026-12-01 23:59","2026-02-29 10:00","2028-02-29 10:00","9999-12-31 23:00","0001-01-01 00:00","2026-12-01 24:00","2026-1-1 10:00"]
seats = ["A1","a2","B10","C5","Z30","A0","A31","AA1","A01","A1"]
def line():
    c = r.choice(tok); a = []
    if c.lower()=="hall": a=[r.choice(nums),r.choice(nums)]
    elif c=="add-movie": a=[r.choice(titles),r.choice(nums)]
    elif c=="add-showing": a=[r.choice(ids)]+r.choice(dates).split()
    elif c=="seats": a=[r.choice(ids)]
    elif c=="book": a=[r.choice(ids),r.choice(['Bob','"Ann Lee"','""'])]+r.sample(seats,r.randint(0,4))
    elif c in("cancel","booking"): a=[r.choice(ids)]
    if r.random()<0.1: a.append("extra")
    sep = r.choice([" "," ","\t","  "])
    s = sep.join([c]+a)
    if r.random()<0.05: s = "  # comment"
    return s + r.choice(["\n"]*8+["\r\n"])
diffs=0; N=int(sys.argv[3])
for i in range(N):
    script = "hall 3 10\nadd-movie Up 96\nadd-showing M1 2026-12-01 10:00\n" + "".join(line() for _ in range(r.randint(5,40)))
    if r.random()<0.3: script=script.replace("exit","noop")
    b = script.encode()
    o1 = subprocess.run(["python3",P],input=b,capture_output=True)
    o2 = subprocess.run(["dotnet",D],input=b,capture_output=True)
    if (o1.stdout,o1.returncode,o1.stderr)!=(o2.stdout,o2.returncode,o2.stderr):
        diffs+=1
        if diffs<=3: print("DIFF", i, repr(script[:300])); print(o1.stdout[-300:]); print(o2.stdout[-300:])
print(f"{N} random scripts, {diffs} differences")
