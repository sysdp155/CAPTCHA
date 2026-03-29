#!/usr/bin/env python3
"""
Analyze CAPTCHA character detection failures
"""

import csv
from collections import defaultdict, Counter

def analyze_character_failures():
    # Read the CSV file
    failures = []
    successes = []
    
    with open('super_captcha_report.csv', 'r') as f:
        reader = csv.DictReader(f)
        for row in reader:
            if row['SuperCorrect'] == 'False':
                failures.append((row['CorrectText'], row['SuperResult']))
            else:
                successes.append((row['CorrectText'], row['SuperResult']))
    
    print(f"Total failures: {len(failures)}")
    print(f"Total successes: {len(successes)}")
    print()
    
    # Analyze character-level failures
    missing_chars = Counter()  # Characters that are completely missing
    wrong_chars = Counter()    # Characters that are detected as something else
    char_confusion = defaultdict(Counter)  # What each character is confused with
    
    for correct, detected in failures:
        # Align strings to find character differences
        correct_chars = list(correct)
        detected_chars = list(detected)
        
        # Simple alignment - pad shorter string
        max_len = max(len(correct_chars), len(detected_chars))
        correct_chars += [''] * (max_len - len(correct_chars))
        detected_chars += [''] * (max_len - len(detected_chars))
        
        for i, (c_char, d_char) in enumerate(zip(correct_chars, detected_chars)):
            if c_char and not d_char:
                # Character completely missing
                missing_chars[c_char] += 1
            elif c_char and d_char and c_char != d_char:
                # Character detected as something else
                wrong_chars[c_char] += 1
                char_confusion[c_char][d_char] += 1
    
    # Print analysis
    print("=== CHARACTERS THAT ARE COMPLETELY MISSING ===")
    for char, count in missing_chars.most_common():
        print(f"'{char}': missing {count} times")
    
    print("\n=== CHARACTERS THAT ARE DETECTED INCORRECTLY ===")
    for char, count in wrong_chars.most_common():
        print(f"'{char}': wrong {count} times")
        # Show what it's confused with
        confusions = char_confusion[char].most_common(3)
        confusion_str = ", ".join([f"'{conf}' ({cnt}x)" for conf, cnt in confusions])
        print(f"    Usually detected as: {confusion_str}")
    
    # Analyze by character type
    print("\n=== FAILURE ANALYSIS BY CHARACTER TYPE ===")
    
    lowercase_failures = Counter()
    uppercase_failures = Counter()
    digit_failures = Counter()
    special_failures = Counter()
    
    all_failed_chars = set(missing_chars.keys()) | set(wrong_chars.keys())
    
    for char in all_failed_chars:
        total_failures = missing_chars[char] + wrong_chars[char]
        
        if char.islower():
            lowercase_failures[char] = total_failures
        elif char.isupper():
            uppercase_failures[char] = total_failures
        elif char.isdigit():
            digit_failures[char] = total_failures
        else:
            special_failures[char] = total_failures
    
    print(f"Lowercase letters with issues: {dict(lowercase_failures.most_common())}")
    print(f"Uppercase letters with issues: {dict(uppercase_failures.most_common())}")
    print(f"Digits with issues: {dict(digit_failures.most_common())}")
    print(f"Special characters with issues: {dict(special_failures.most_common())}")
    
    # Find characters that work well
    print("\n=== CHARACTERS THAT WORK WELL ===")
    all_chars_in_successes = set()
    for correct, detected in successes:
        all_chars_in_successes.update(correct)
    
    working_chars = all_chars_in_successes - all_failed_chars
    print(f"Characters with no failures: {sorted(working_chars)}")

if __name__ == "__main__":
    analyze_character_failures()