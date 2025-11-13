import { type FieldValues, useController, type UseControllerProps } from "react-hook-form"
import { DateTimePicker, type DateTimePickerProps } from '@mui/x-date-pickers';

type Props<T extends FieldValues> =
    UseControllerProps<T> &
    Omit<DateTimePickerProps, 'value' | 'onChange'>

export default function DateTimeInput<T extends FieldValues>(props: Props<T>) {
    const { control, name, rules, defaultValue, ...pickerProps } = props as UseControllerProps<T> & Record<string, unknown>;
    const { field, fieldState } = useController({ control, name, rules, defaultValue });

    return (
        <DateTimePicker
            {...(pickerProps as DateTimePickerProps)}
            value={field.value ? new Date(field.value as string | number | Date) : null}
            onChange={value => {
                field.onChange(value ? new Date(value) : null)
            }}
            sx={{ width: '100%' }}
            slotProps={{
                textField: {
                    onBlur: field.onBlur,
                    error: !!fieldState.error,
                    helperText: fieldState.error?.message
                }
            }}
        />
    )
}