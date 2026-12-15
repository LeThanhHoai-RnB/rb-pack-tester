"""Sinh test/par_table.h (ten tham so cho ban chay tren may tinh) tu src/core/dcd_params.h. Chay lai sau khi them / bot tham so."""
import os, re
HERE = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(HERE, '..', 'src', 'core', 'dcd_params.h'), encoding='utf-8').read()
body = src[src.index('typedef struct {'):src.index('} dcd_params_t;')]
rows = re.findall(r'^\s*(float|uint32_t)\s+(\w+);', body, re.M)
out = ['/* par_table.h - TU SINH boi gen_params.py: ten tham so cho ban chay tren may tinh */', '#define PAR_TABLE(X_F, X_U) \\']
out += ['    %s(%s) \\' % ('X_F' if t == 'float' else 'X_U', n) for t, n in rows]
open(os.path.join(HERE, 'par_table.h'), 'w', encoding='utf-8', newline='\n').write('\n'.join(out) + '\n\n')
print('par_table.h:', len(rows), 'tham so')
