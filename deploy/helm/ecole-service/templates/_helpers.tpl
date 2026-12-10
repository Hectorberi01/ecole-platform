{{- define "ecole-service.name" -}}
{{- required "service.slug est obligatoire" .Values.service.slug | trunc 63 | trimSuffix "-" -}}
{{- end -}}

{{- define "ecole-service.labels" -}}
app.kubernetes.io/name: {{ include "ecole-service.name" . }}
app.kubernetes.io/part-of: ecole-platform
app.kubernetes.io/managed-by: {{ .Release.Service }}
helm.sh/chart: {{ .Chart.Name }}-{{ .Chart.Version }}
{{- end -}}

{{- define "ecole-service.selector" -}}
app.kubernetes.io/name: {{ include "ecole-service.name" . }}
{{- end -}}
