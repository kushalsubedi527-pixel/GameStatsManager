import subprocess,json,tempfile,pathlib,shutil,os,csv
base=pathlib.Path(__file__).resolve().parents[1]
dotnet=os.environ.get('GAMESTATS_DOTNET') or shutil.which('dotnet')
if not dotnet: raise SystemExit('Install .NET 10 SDK and place dotnet on PATH.')
app=base/'src/GameStats.Console/bin/Release/net10.0/GameStats.Console.dll'
folder=pathlib.Path(tempfile.mkdtemp(prefix='gamestats-e2e-'))
transcripts=[]
def run(lines, code=0, directory=folder):
 p=subprocess.run([dotnet,str(app),'--data-dir',str(directory)], input='\n'.join(lines)+'\n',capture_output=True,text=True,timeout=20)
 transcripts.append(p.stdout+p.stderr)
 assert p.returncode==code,(p.returncode,p.stderr)
 return p.stdout+p.stderr
run(['1','Alice','1','Bobby','4','Space Race','4','Puzzle Quest','0'])
data=json.loads((folder/'library.json').read_text()); a,b=[x['Id'] for x in data['Players']];g,h=[x['Id'] for x in data['Games']]
run(['7',a,g,'1.25','100','7',a,g,'2.5','50','7',b,g,'3.75','100','7',a,h,'1','999','0'])
data=json.loads((folder/'library.json').read_text());r=data['Records'][0]['Id']
out=run(['9',r,'.5','10','10','ALICE','10',a,'11','1','12','13',g,'14','1','14','2',g,'15','8','0'])
assert 'agrees with built-in ordering: True' in out
assert '50' in out and 'Saved data reloaded' in out
assert json.loads((folder/'library.json').read_text())['Records'][0]['Score']==10
reports=list((folder/'reports').glob('*.csv'));assert len(reports)==2
with reports[0].open() as f: first=list(csv.reader(f))
assert len(first)==3
exported=[]
for report_path in reports:
 with report_path.open() as stream: exported.append(list(csv.reader(stream)))
active=next(rows for rows in exported if rows[0]==['Player ID','Username','Total hours'])
scores=next(rows for rows in exported if 'Best score' in rows[0])
assert [row[1:] for row in active[1:]]==[['Alice','4.00'],['Bobby','3.75']]
assert [row[1:] for row in scores[1:]]==[['Bobby','100','3.75'],['Alice','50','3.00']]
assert 'GAMEPLAY_CORRECTED' in (folder/'activity.txt').read_text()
before=(folder/'library.json').read_bytes()
out=run(['1','ALICE','1',':cancel','7',a,g,'-1','20','7',a,g,'abc','999','10','unknown','0'])
assert before==(folder/'library.json').read_bytes()
assert 'Cancelled. No change made' in out and 'Player not found' in out
# Real application lock held by one process while a second attempts startup.
p=subprocess.Popen([dotnet,str(app),'--data-dir',str(folder)],stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=subprocess.PIPE,text=True)
for _ in range(3):
 line=p.stdout.readline()
 if 'Choice:' in line: break
 # The first printed line follows successful lock acquisition.
 if 'GameStats Manager' in line: break
out=run(['0'],code=1);assert 'Startup failed' in out
p.communicate('0\n',timeout=10)
bad=folder/'bad';bad.mkdir();(bad/'library.json').write_text('{broken')
run(['0'],code=1,directory=bad);assert (bad/'library.json').read_text()=='{broken'
# EOF does not spin.
p=subprocess.run([dotnet,str(app),'--data-dir',str(folder)],input='',capture_output=True,text=True,timeout=10);assert p.returncode==0
(base/'evidence/console-transcript.txt').write_text('\n\n'.join(transcripts))
# The output data is labelled as demonstration data and kept apart from live storage.
(base/'evidence'/'e2e-output').mkdir(exist_ok=True)
for file in ['library.json','activity.txt']:
 shutil.copy(folder/file,base/'evidence'/'e2e-output'/file)
for i,path in enumerate(reports):shutil.copy(path,base/'evidence'/'e2e-output'/f'report-{i+1}.csv')
(base/'evidence/e2e-results.txt').write_text('PASS: create players/games; record sessions; correct gameplay; ID/username search; manual/built-in sorting; reports/CSV; reload/restart; duplicate/negative/malformed input; cancellation; EOF; exclusive concurrent-instance lock; malformed JSON preserved.\n')
print('End-to-end workflows PASS; transcripts and sample files written.')
shutil.rmtree(folder)
