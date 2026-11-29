#!/bin/sh
# Language-neutral conformance runner (part of the spec; see CLAUDE.md Rule 3, D-011, D-014).
#
# Usage:  sh conformance/run.sh <command> [command-args...]
#   e.g.  sh conformance/run.sh dotnet "$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"
#         sh conformance/run.sh python3 "$PWD/cinema_booking.py"
# Each case runs with its own case directory as the working directory, so any path in the command must be absolute.
#
# For every directory in conformance/cases/ (sorted by name) the runner:
#   1. appends each line of args.txt (if present) to the command as one extra argument (an empty line is an
#      empty-string argument);
#   2. runs the command, from inside the case directory, with stdin redirected from input.txt (no prompt expected);
#      file-mode cases name files relative to the case directory (e.g. --file script.txt);
#   3. compares stdout byte-for-byte with expected-stdout.txt and requires stderr to be empty;
#   4. compares the exit code with the integer in expected-exit-code.txt.
# No per-case timeout is enforced (POSIX sh has no portable timeout); a hanging implementation hangs the run.
# It prints one PASS/FAIL line per case and a summary, and exits 0 only if every case passes.

set -u

if [ "$#" -lt 1 ]; then
  echo "usage: sh conformance/run.sh <command> [command-args...]" >&2
  exit 2
fi

cases_dir=$(cd "$(dirname "$0")" && pwd)/cases
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT

run_case() {
  case_dir=$1
  shift
  if [ -f "$case_dir/args.txt" ]; then
    while IFS= read -r arg || [ -n "$arg" ]; do
      set -- "$@" "$arg"
    done < "$case_dir/args.txt"
  fi
  (cd "$case_dir" && "$@" < input.txt > "$tmp/stdout" 2> "$tmp/stderr")
  echo "$?" > "$tmp/code"
}

pass=0
fail=0
for case_dir in "$cases_dir"/*/; do
  case_dir=${case_dir%/}
  name=$(basename "$case_dir")
  run_case "$case_dir" "$@"
  expected_code=$(tr -d ' \t\r\n' < "$case_dir/expected-exit-code.txt")
  actual_code=$(cat "$tmp/code")
  if cmp -s "$tmp/stdout" "$case_dir/expected-stdout.txt" && [ "$actual_code" = "$expected_code" ] && [ ! -s "$tmp/stderr" ]; then
    echo "PASS $name"
    pass=$((pass + 1))
  else
    echo "FAIL $name (exit code: expected $expected_code, got $actual_code; stderr bytes: $(wc -c < "$tmp/stderr" | tr -d ' '))"
    diff "$case_dir/expected-stdout.txt" "$tmp/stdout" | head -n 20
    fail=$((fail + 1))
  fi
done

echo "Passed: $pass, Failed: $fail"
[ "$fail" -eq 0 ]
