"""Resumen de TRX/Cobertura sin dependencias; sirve localmente y en Actions."""
import argparse
import json
import os
from pathlib import Path
import xml.etree.ElementTree as E

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('directory',type=Path)
    parser.add_argument('--min-line-rate',type=float,default=0.65)
    args=parser.parse_args()
    reports=list(args.directory.rglob('*.trx'))
    coverage=list(args.directory.glob('*/coverage.cobertura.xml'))
    if len(reports)!=5 or len(coverage)!=5:
        raise SystemExit(f'Ejecución incompleta: se esperan 5 TRX y 5 coberturas, hay {len(reports)} y {len(coverage)}. Use una carpeta de resultados nueva.')
    totals={'total':0,'passed':0,'failed':0,'notExecuted':0}
    ns={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}
    for report in reports:
        counters=E.parse(report).find('.//t:Counters',ns)
        if counters is None:raise SystemExit(f'Faltan contadores: {report}')
        for key in totals:totals[key]+=int(counters.attrib.get(key,'0'))
    packages={}
    for report in coverage:
        for package in E.parse(report).findall('.//package'):
            packages[package.attrib['name']]={'lineRate':float(package.attrib['line-rate']),'branchRate':float(package.attrib['branch-rate'])}
    summary={'tests':totals,'coverage':packages,'minimumLineRate':args.min_line_rate}
    (args.directory/'summary.json').write_text(json.dumps(summary,indent=2)+'\n',encoding='utf-8')
    print(json.dumps(summary,indent=2))
    markdown=f"Pruebas: {totals['passed']}/{totals['total']} aprobadas.\n\n| Proyecto | Líneas | Ramas |\n| --- | ---: | ---: |\n"
    for name,rates in sorted(packages.items()):markdown+=f"| {name} | {rates['lineRate']:.2%} | {rates['branchRate']:.2%} |\n"
    if os.environ.get('GITHUB_STEP_SUMMARY'):
        with open(os.environ['GITHUB_STEP_SUMMARY'],'a',encoding='utf-8') as file:file.write(markdown)
    if totals['failed'] or totals['notExecuted'] or any(p['lineRate']<args.min_line_rate for p in packages.values()):
        raise SystemExit('Pruebas fallidas/omitidas o cobertura por debajo del umbral configurado')

if __name__=='__main__':main()
